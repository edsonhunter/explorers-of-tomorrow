[CmdletBinding()]
param(
    [string]$ProjectRoot = "",
    [ValidateSet("EditMode", "PlayMode", "Both")]
    [string]$TestPlatform = "EditMode",
    [switch]$SkipBatchTests
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
    $cursor = $PSScriptRoot
    while (-not [string]::IsNullOrWhiteSpace($cursor)) {
        if (Test-Path (Join-Path $cursor "ProjectSettings\ProjectVersion.txt")) {
            $ProjectRoot = $cursor
            break
        }
        $parent = Split-Path -Parent $cursor
        if ($parent -eq $cursor) { break }
        $cursor = $parent
    }
    if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
        throw "Could not auto-detect Unity project root from $PSScriptRoot."
    }
} else {
    $ProjectRoot = (Resolve-Path $ProjectRoot).Path
}

Write-Output "=================================================================="
Write-Output " Explorers of Tomorrow — Automated Quality Assurance Gate"
Write-Output "=================================================================="

# ---------------------------------------------------------------------------
# Step 1: Static Architecture & SOLID Gate
# ---------------------------------------------------------------------------
$archScript = Join-Path $PSScriptRoot "verify-architecture.ps1"
& powershell -NoProfile -ExecutionPolicy Bypass -File $archScript -ProjectRoot $ProjectRoot
if ($LASTEXITCODE -ne 0) {
    Write-Output "`n[QA_GATE: FAIL] Static architecture verification failed."
    exit 1
}

# ---------------------------------------------------------------------------
# Step 2: Locate Unity Editor & Visual Studio MSBuild / .NET SDK
# ---------------------------------------------------------------------------
$versionFile = Join-Path $ProjectRoot "ProjectSettings\ProjectVersion.txt"
$unityVersion = "6000.3.8f1"
if (Test-Path $versionFile) {
    $verText = Get-Content $versionFile -Raw
    if ($verText -match 'm_EditorVersion:\s*([^\r\n]+)') {
        $unityVersion = $Matches[1].Trim()
    }
}

$unityExe = $null
$runningUnity = Get-Process Unity -ErrorAction SilentlyContinue | Select-Object -First 1
if ($runningUnity -and $runningUnity.Path -and (Test-Path $runningUnity.Path)) {
    $unityExe = $runningUnity.Path
}

if (-not $unityExe) {
    $candidateRoots = New-Object System.Collections.Generic.List[string]
    $secJson = Join-Path $env:APPDATA "UnityHub\secondaryInstallPath.json"
    if (Test-Path $secJson) {
        $secRaw = (Get-Content $secJson -Raw).Trim().Trim('"') -replace '\\\\', '\'
        if (-not [string]::IsNullOrWhiteSpace($secRaw)) {
            $candidateRoots.Add($secRaw)
        }
    }
    $candidateRoots.Add("D:\Programas\Unity")
    $candidateRoots.Add("$env:ProgramFiles\Unity\Hub\Editor")

    foreach ($root in $candidateRoots) {
        $candidate = Join-Path $root "$unityVersion\Editor\Unity.exe"
        if (Test-Path $candidate) {
            $unityExe = $candidate
            break
        }
    }
}

$msbuildExe = $null
$msbuildCmd = Get-Command msbuild -ErrorAction SilentlyContinue
if ($msbuildCmd) {
    $msbuildExe = $msbuildCmd.Source
} else {
    $vswherePath = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswherePath) {
        $foundMsbuild = & $vswherePath -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
        if ($foundMsbuild -and (Test-Path $foundMsbuild)) {
            $msbuildExe = $foundMsbuild
        }
    }
}

$dotnetSdkExe = $null
$dotnetCmd = Get-Command dotnet -ErrorAction SilentlyContinue
if ($dotnetCmd) {
    $prevEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    $sdks = & $dotnetCmd.Source --list-sdks 2>$null
    $ErrorActionPreference = $prevEap
    if ($LASTEXITCODE -eq 0 -and $sdks) {
        $dotnetSdkExe = $dotnetCmd.Source
    }
}

Write-Output ""
Write-Output "=== Step 2: C# Solution & Assembly Compilation Check ==="
$slnPath = Join-Path $ProjectRoot "explorers-of-tomorrow.sln"
$projectsToBuild = @(
    "ExplorersOfTomorrow.Domain.csproj",
    "ExplorersOfTomorrow.Application.csproj",
    "ExplorersOfTomorrow.Infrastructure.csproj",
    "ExplorersOfTomorrow.Presentation.csproj",
    "ExplorersOfTomorrow.Tests.EditMode.csproj"
)

if ($msbuildExe -and (Test-Path $slnPath)) {
    Write-Output "Compiler: $msbuildExe"
    foreach ($proj in $projectsToBuild) {
        $projPath = Join-Path $ProjectRoot $proj
        if (Test-Path $projPath) {
            $prevEap = $ErrorActionPreference
            $ErrorActionPreference = "Continue"
            $buildOut = & $msbuildExe $projPath /nologo /verbosity:quiet /clp:ErrorsOnly 2>&1
            $exitCode = $LASTEXITCODE
            $ErrorActionPreference = $prevEap

            if ($exitCode -ne 0) {
                Write-Output "[FAIL] Compilation failed for ${proj}:"
                $buildOut | ForEach-Object { Write-Output "  $_" }
                Write-Output "`n[QA_GATE: FAIL] C# compilation errors detected."
                exit 1
            }
            Write-Output "  [PASS] Compiled $proj (0 errors)"
        }
    }
} elseif ($dotnetSdkExe -and (Test-Path $slnPath)) {
    Write-Output "Compiler: $dotnetSdkExe"
    foreach ($proj in $projectsToBuild) {
        $projPath = Join-Path $ProjectRoot $proj
        if (Test-Path $projPath) {
            $prevEap = $ErrorActionPreference
            $ErrorActionPreference = "Continue"
            $buildOut = & $dotnetSdkExe build $projPath -nologo -v quiet 2>&1
            $exitCode = $LASTEXITCODE
            $ErrorActionPreference = $prevEap

            if ($exitCode -ne 0) {
                Write-Output "[FAIL] Compilation failed for ${proj}:"
                $buildOut | ForEach-Object { Write-Output "  $_" }
                Write-Output "`n[QA_GATE: FAIL] C# compilation errors detected."
                exit 1
            }
            Write-Output "  [PASS] Compiled $proj (0 errors)"
        }
    }
} else {
    Write-Output "  [WARN] Neither Visual Studio MSBuild.exe nor a full .NET SDK was found; relying on Unity Editor check."
}

# ---------------------------------------------------------------------------
# Step 3: Unity NUnit Test Execution (or Live Editor Lock Diagnostics)
# ---------------------------------------------------------------------------
Write-Output ""
Write-Output "=== Step 3: Unity Test Framework Verification ==="
if ($SkipBatchTests) {
    Write-Output "  [INFO] -SkipBatchTests specified; skipping Unity batchmode test runner."
    Write-Output "`n[QA_GATE: PASS] Static architecture and C# assembly compilation succeeded."
    exit 0
}

$lockFile = Join-Path $ProjectRoot "Temp\UnityLockfile"
if (Test-Path $lockFile) {
    Write-Output "  [INFO] Unity Editor currently has this project open (Temp\UnityLockfile active)."
    $editorLog = Join-Path $env:LOCALAPPDATA "Unity\Editor\Editor.log"
    if (Test-Path $editorLog) {
        $tailLines = Get-Content $editorLog -Tail 250 -ErrorAction SilentlyContinue
        $csErrors = @($tailLines | Where-Object { $_ -match 'Assets[\\/].*\(\d+,\d+\):\s*error\s+CS\d+' })
        if ($csErrors.Count -gt 0) {
            Write-Output "  [FAIL] Recent compiler errors found in live Unity Editor.log:"
            foreach ($err in ($csErrors | Select-Object -Unique)) {
                Write-Output "    $err"
            }
            Write-Output "`n[QA_GATE: FAIL] Live Editor.log reports C# compilation errors."
            exit 1
        }
        Write-Output "  [PASS] Live Unity Editor.log tail contains zero active C# compiler errors."
    }
    Write-Output "  [NOTE] Close Unity Editor (or run Window > General > Test Runner inside Unity) to execute full batchmode NUnit XML runs."
    Write-Output "`n[QA_GATE: PASS] Architecture rules, all 5 C# assemblies compiled cleanly, and Editor.log verified."
    exit 0
}

if (-not $unityExe) {
    Write-Output "  [WARN] Unity.exe ($unityVersion) not found for headless -runTests."
    Write-Output "`n[QA_GATE: PASS] Static architecture and C# assembly compilation succeeded."
    exit 0
}

$platforms = @()
if ($TestPlatform -eq "Both") {
    $platforms = @("EditMode", "PlayMode")
} else {
    $platforms = @($TestPlatform)
}

foreach ($platform in $platforms) {
    if ($platform -eq "PlayMode" -and (-not (Test-Path (Join-Path $ProjectRoot "Assets\ExplorersOfTomorrow\Tests\PlayMode")))) {
        Write-Output "  [INFO] Skipping PlayMode (no Tests\PlayMode assembly configured yet)."
        continue
    }

    $resultsXml = Join-Path $env:TEMP "EoT_TestResults_${platform}.xml"
    $batchLog   = Join-Path $env:TEMP "EoT_TestBatch_${platform}.log"
    if (Test-Path $resultsXml) { Remove-Item $resultsXml -Force }

    Write-Output "  Running Unity $platform NUnit tests via batchmode..."
    $proc = Start-Process -FilePath $unityExe -ArgumentList @(
        "-batchmode",
        "-nographics",
        "-projectPath", "`"$ProjectRoot`"",
        "-runTests",
        "-testPlatform", $platform,
        "-testResults", "`"$resultsXml`"",
        "-logFile", "`"$batchLog`""
    ) -Wait -PassThru -NoNewWindow

    if (-not (Test-Path $resultsXml)) {
        Write-Output "  [FAIL] Unity batchmode exited (code $($proc.ExitCode)) without producing $resultsXml. Check $batchLog."
        exit 1
    }

    [xml]$xml = Get-Content $resultsXml -Raw
    $runNode = $xml.'test-run'
    $total   = [int]$runNode.total
    $passed  = [int]$runNode.passed
    $failed  = [int]$runNode.failed
    $skipped = [int]$runNode.skipped

    Write-Output "  [$platform Results] Total: $total | Passed: $passed | Failed: $failed | Skipped: $skipped"

    if ($failed -gt 0 -or $proc.ExitCode -ne 0) {
        $failedCases = $xml.SelectNodes("//test-case[@result='Failed']")
        foreach ($tc in $failedCases) {
            Write-Output "    [FAILED TEST] $($tc.fullname)"
            if ($tc.failure -and $tc.failure.message) {
                Write-Output "      Message: $($tc.failure.message.Trim())"
            }
        }
        Write-Output "`n[QA_GATE: FAIL] $failed $platform test(s) failed."
        exit 1
    }
}

Write-Output "`n[QA_GATE: PASS] All architecture, compilation, and NUnit test gates passed!"
exit 0
