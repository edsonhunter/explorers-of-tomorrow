[CmdletBinding()]
param(
    [string]$ProjectRoot = ""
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

$scriptsRoot = Join-Path $ProjectRoot "Assets\ExplorersOfTomorrow\Scripts"
$assetsEotRoot = Join-Path $ProjectRoot "Assets\ExplorersOfTomorrow"

$failures = New-Object System.Collections.Generic.List[string]
$warnings = New-Object System.Collections.Generic.List[string]

function Get-RelativePath([string]$fullPath) {
    if ($fullPath.StartsWith($ProjectRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
        return $fullPath.Substring($ProjectRoot.Length).TrimStart('\', '/')
    }
    return $fullPath
}

Write-Output "=== Explorers of Tomorrow: Static Architecture & SOLID Verifier ==="
Write-Output "Workspace: $ProjectRoot"

# ---------------------------------------------------------------------------
# 1. Verify .asmdef Layer Contracts
# ---------------------------------------------------------------------------
$domainAsmPath = Join-Path $scriptsRoot "Domain\ExplorersOfTomorrow.Domain.asmdef"
$appAsmPath    = Join-Path $scriptsRoot "Application\ExplorersOfTomorrow.Application.asmdef"
$infraAsmPath  = Join-Path $scriptsRoot "Infrastructure\ExplorersOfTomorrow.Infrastructure.asmdef"
$presAsmPath   = Join-Path $scriptsRoot "Presentation\ExplorersOfTomorrow.Presentation.asmdef"

foreach ($p in @($domainAsmPath, $appAsmPath, $infraAsmPath, $presAsmPath)) {
    if (-not (Test-Path $p)) {
        $failures.Add("Missing required assembly definition: $(Get-RelativePath $p)")
    }
}

if (Test-Path $domainAsmPath) {
    $domainAsm = Get-Content $domainAsmPath -Raw | ConvertFrom-Json
    if (-not [bool]$domainAsm.noEngineReferences) {
        $failures.Add("Domain.asmdef MUST set 'noEngineReferences: true'.")
    }
    if (@($domainAsm.references).Count -gt 0) {
        $failures.Add("Domain.asmdef MUST have zero assembly references (found: $($domainAsm.references -join ', ')).")
    }
}

if (Test-Path $appAsmPath) {
    $appAsm = Get-Content $appAsmPath -Raw | ConvertFrom-Json
    if (-not [bool]$appAsm.noEngineReferences) {
        $failures.Add("Application.asmdef MUST set 'noEngineReferences: true'.")
    }
    $badAppRefs = @($appAsm.references | Where-Object { $_ -ne "ExplorersOfTomorrow.Domain" })
    if ($badAppRefs.Count -gt 0) {
        $failures.Add("Application.asmdef may ONLY reference ExplorersOfTomorrow.Domain (found illegal refs: $($badAppRefs -join ', ')).")
    }
}

if (Test-Path $infraAsmPath) {
    $infraAsm = Get-Content $infraAsmPath -Raw | ConvertFrom-Json
    $allowedInfra = @("ExplorersOfTomorrow.Domain", "ExplorersOfTomorrow.Application")
    $badInfraRefs = @($infraAsm.references | Where-Object { $allowedInfra -notcontains $_ })
    if ($badInfraRefs.Count -gt 0) {
        $failures.Add("Infrastructure.asmdef has illegal references: $($badInfraRefs -join ', ').")
    }
}

if (Test-Path $presAsmPath) {
    $presAsm = Get-Content $presAsmPath -Raw | ConvertFrom-Json
    if (@($presAsm.references) -contains "ExplorersOfTomorrow.Infrastructure") {
        $warnings.Add("Presentation.asmdef still references ExplorersOfTomorrow.Infrastructure (tracked DIP debt: keep views decoupled via Application ports).")
    }
}

# ---------------------------------------------------------------------------
# 2. Zero Unity / Outer-Layer Imports in Domain & Application
# ---------------------------------------------------------------------------
$pureLayers = @(
    @{ Name = "Domain"; Path = (Join-Path $scriptsRoot "Domain"); ForbiddenRegex = '^\s*using\s+(UnityEngine|UnityEditor|TMPro|DG\.Tweening|ExplorersOfTomorrow\.(Application|Infrastructure|Presentation))\b' },
    @{ Name = "Application"; Path = (Join-Path $scriptsRoot "Application"); ForbiddenRegex = '^\s*using\s+(UnityEngine|UnityEditor|TMPro|DG\.Tweening|ExplorersOfTomorrow\.(Infrastructure|Presentation))\b' }
)

foreach ($layer in $pureLayers) {
    if (Test-Path $layer.Path) {
        $csFiles = Get-ChildItem -Path $layer.Path -Recurse -Filter "*.cs"
        foreach ($file in $csFiles) {
            $lineNo = 0
            foreach ($line in (Get-Content $file.FullName)) {
                $lineNo++
                if ($line -match $layer.ForbiddenRegex) {
                    $failures.Add("$($layer.Name) purity violation at $(Get-RelativePath $file.FullName):$lineNo -> '$($line.Trim())'")
                }
            }
        }
    }
}

# ---------------------------------------------------------------------------
# 3. Presentation *View.cs -> Infrastructure Leak Freeze
# ---------------------------------------------------------------------------
$frozenInfraViewAllowlist = @(
    "FieldJournalView.cs",
    "HomeView.cs",
    "MapSelectionView.cs"
)

$presDir = Join-Path $scriptsRoot "Presentation"
if (Test-Path $presDir) {
    $viewFiles = Get-ChildItem -Path $presDir -Recurse -Filter "*View.cs"
    foreach ($vf in $viewFiles) {
        $raw = Get-Content $vf.FullName -Raw
        $hasInfraUsing = $raw -match '(?m)^\s*using\s+ExplorersOfTomorrow\.Infrastructure\b'
        $hasStaticRoot = $raw -match '\bGameCompositionRoot\.Instance\b'
        if ($hasInfraUsing -or $hasStaticRoot) {
            if ($frozenInfraViewAllowlist -contains $vf.Name) {
                $warnings.Add("Legacy Infrastructure reference in $(Get-RelativePath $vf.FullName) (frozen baseline - refactor toward Application ports when touched).")
            } else {
                $failures.Add("New Presentation->Infrastructure leak in $(Get-RelativePath $vf.FullName): *View classes must not import Infrastructure or call GameCompositionRoot.Instance.")
            }
        }
    }
}

# ---------------------------------------------------------------------------
# 4. Banned Legacy Anti-Patterns, DOTween Safety & SRP File Size Caps
# ---------------------------------------------------------------------------
$bannedPatterns = @(
    @{ Name = "Service-locator GameObject.Find / FindObjectOfType"; Regex = '\b(GameObject\.Find|GameObject\.FindWithTag|GameObject\.FindGameObjectsWithTag|Object\.FindObjectOfType|Object\.FindFirstObjectByType|FindWithTag|FindObjectOfType|FindFirstObjectByType)\s*(<|\()'; AllowFiles = @() },
    @{ Name = "Resources.Load runtime lookup"; Regex = '\bResources\.Load(All|Async)?\s*(<|\()'; AllowFiles = @() },
    @{ Name = "PlayerPrefs persistence"; Regex = '\bPlayerPrefs\.'; AllowFiles = @("LegacyMapMigration.cs") },
    @{ Name = "PlayerPrefs write inside migration"; Regex = '\bPlayerPrefs\.Set'; AllowFiles = @() },
    @{ Name = "Legacy IMGUI OnGUI()"; Regex = '\bvoid\s+OnGUI\s*\('; AllowFiles = @() },
    @{ Name = "Biased LINQ OrderBy(Random)"; Regex = '\.OrderBy(Descending)?\s*\([^)]*Random\.'; AllowFiles = @() },
    @{ Name = "Reparenting Camera.main"; Regex = 'Camera\.main\.transform\.SetParent\s*\('; AllowFiles = @() }
)

# Frozen line-count ceilings for pre-existing procedural views/coordinators/repos (cannot grow; all new files capped at 300 LOC)
$legacyLineCeilings = @{
    "FieldJournalView.cs"      = 1085
    "MapListPanelView.cs"      = 625
    "CampShopView.cs"          = 615
    "SettingsModalView.cs"     = 565
    "MapEditorToolbarView.cs"  = 425
    "MapEditorCoordinator.cs"  = 425
    "GameplayCoordinator.cs"   = 390
    "JsonFileMapRepository.cs" = 335
    "BoardGrid.cs"             = 320
    "MapSelectionView.cs"      = 305
}

if (Test-Path $scriptsRoot) {
    $allScriptFiles = Get-ChildItem -Path $scriptsRoot -Recurse -Filter "*.cs"
    foreach ($file in $allScriptFiles) {
        $lines = @(Get-Content $file.FullName)
        $lineCount = $lines.Count
        $relPath = Get-RelativePath $file.FullName
        $raw = $lines -join "`n"

        # Strip single-line comments before matching anti-patterns
        for ($i = 0; $i -lt $lineCount; $i++) {
            $codeLine = ($lines[$i] -replace '//.*$', '')
            if ([string]::IsNullOrWhiteSpace($codeLine)) { continue }

            foreach ($rule in $bannedPatterns) {
                if (($rule.AllowFiles -notcontains $file.Name) -and ($codeLine -match $rule.Regex)) {
                    $failures.Add("Banned pattern [$($rule.Name)] at ${relPath}:$($i + 1) -> '$($lines[$i].Trim())'")
                }
            }
        }

        # DOTween safety check
        if ($raw -match '(?m)^\s*using\s+DG\.Tweening\s*;') {
            $createsTween = $raw -match '\b(DOTween\.Sequence|\.DO[A-Z][A-Za-z]+)\s*\('
            $linksOrKills = $raw -match '\.(SetLink|Kill)\s*\(|\bDOTween\.Kill\s*\('
            if ($createsTween -and (-not $linksOrKills)) {
                $failures.Add("DOTween lifecycle hazard in ${relPath}: creates tweens without .SetLink(gameObject) or .Kill().")
            }
        }

        # SRP line budget check
        if ($legacyLineCeilings.ContainsKey($file.Name)) {
            $ceiling = $legacyLineCeilings[$file.Name]
            if ($lineCount -gt $ceiling) {
                $failures.Add("SRP ceiling exceeded in frozen legacy file ${relPath}: $lineCount lines (frozen ceiling: $ceiling). Extract sub-views/presenters instead of growing it.")
            } elseif ($lineCount -gt 300) {
                $warnings.Add("SRP legacy debt: ${relPath} is $lineCount lines (target <= 250-300; frozen ceiling: $ceiling).")
            }
        } else {
            if ($lineCount -gt 300) {
                $failures.Add("SRP violation in ${relPath}: $lineCount lines exceeds the 300-line hard cap for classes. Split responsibilities.")
            } elseif ($lineCount -gt 250) {
                $warnings.Add("SRP size advisory: ${relPath} is $lineCount lines (target <= 250 lines, cap 300).")
            }
        }
    }
}

# ---------------------------------------------------------------------------
# 5. Unity .meta File Parity Check under Assets/ExplorersOfTomorrow
# ---------------------------------------------------------------------------
if (Test-Path $assetsEotRoot) {
    $allItems = Get-ChildItem -Path $assetsEotRoot -Recurse -Force
    foreach ($item in $allItems) {
        if ($item.Name.StartsWith(".")) { continue }
        if ($item.Extension -eq ".meta") {
            $targetPath = $item.FullName.Substring(0, $item.FullName.Length - 5)
            if (-not (Test-Path -LiteralPath $targetPath)) {
                $failures.Add("Orphaned Unity .meta file without asset/folder: $(Get-RelativePath $item.FullName)")
            }
        } else {
            $metaPath = $item.FullName + ".meta"
            if (-not (Test-Path -LiteralPath $metaPath)) {
                $warnings.Add("Missing Unity .meta file (open/focus Unity Editor or generate GUID before referencing in YAML): $(Get-RelativePath $item.FullName)")
            }
        }
    }
}

# ---------------------------------------------------------------------------
# Summary Output
# ---------------------------------------------------------------------------
Write-Output ""
if ($warnings.Count -gt 0) {
    Write-Output " Advisories / Tracked Legacy Debt ($($warnings.Count)):"
    foreach ($w in $warnings) {
        Write-Output "  [WARN] $w"
    }
    Write-Output ""
}

if ($failures.Count -gt 0) {
    Write-Output " Architecture Verification FAILED ($($failures.Count) violation(s)):"
    foreach ($f in $failures) {
        Write-Output "  [FAIL] $f"
    }
    exit 1
}

Write-Output " [PASS] All Clean Architecture, .asmdef, anti-pattern, DOTween, and SRP ceiling gates passed."
exit 0
