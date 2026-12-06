using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ExplorersOfTomorrow.Presentation.Common;
using NUnit.Framework;
using UnityEngine;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class UiThemeAssetValidationTests
    {
        private static string ResolveProjectRoot()
        {
            string current = Directory.GetCurrentDirectory();
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(current); i++)
            {
                if (Directory.Exists(Path.Combine(current, "Assets", "ExplorersOfTomorrow", "Data", "UI")))
                {
                    return current;
                }

                current = Directory.GetParent(current)?.FullName;
            }

            string fromBase = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(fromBase); i++)
            {
                if (Directory.Exists(Path.Combine(fromBase, "Assets", "ExplorersOfTomorrow", "Data", "UI")))
                {
                    return fromBase;
                }

                fromBase = Directory.GetParent(fromBase)?.FullName;
            }

            string repoFallback = @"d:\Trabalho\Projetos\Unity\explorers-of-tomorrow";
            if (Directory.Exists(Path.Combine(repoFallback, "Assets", "ExplorersOfTomorrow", "Data", "UI")))
            {
                return repoFallback;
            }

            throw new DirectoryNotFoundException("Could not locate project root directory.");
        }

        [Test]
        public void UiStyleHelper_ShouldUseSliced_ReturnsTrueOnlyWhenAnyBorderIsPositive()
        {
            Assert.IsFalse(UiStyleHelper.ShouldUseSliced(0f, 0f, 0f, 0f));
            Assert.IsFalse(UiStyleHelper.ShouldUseSliced(Vector4.zero));

            Assert.IsTrue(UiStyleHelper.ShouldUseSliced(12f, 0f, 0f, 0f));
            Assert.IsTrue(UiStyleHelper.ShouldUseSliced(0f, 14f, 0f, 0f));
            Assert.IsTrue(UiStyleHelper.ShouldUseSliced(0f, 0f, 10f, 0f));
            Assert.IsTrue(UiStyleHelper.ShouldUseSliced(0f, 0f, 0f, 4f));
            Assert.IsTrue(UiStyleHelper.ShouldUseSliced(new Vector4(12f, 12f, 12f, 12f)));
        }

        [Test]
        public void UiThemeRegistry_ResetForTests_ClearsCurrentAndResolveNullReturnsNull()
        {
            UiThemeRegistry.ResetForTests();
            Assert.IsNull(UiThemeRegistry.Current);
            Assert.IsNull(UiThemeRegistry.Resolve(null));

            UiThemeRegistry.Register(null);
            Assert.IsNull(UiThemeRegistry.Current);
        }

        [Test]
        public void UiThemeAsset_ReferencesValidSlicedSpritesFontAndIsWiredInPrefabAndScenes()
        {
            string root = ResolveProjectRoot();
            string themeAssetPath = Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Data", "UI", "UiTheme.asset");
            string themeMetaPath = themeAssetPath + ".meta";
            Assert.IsTrue(File.Exists(themeAssetPath), $"Missing UiTheme.asset at {themeAssetPath}");
            Assert.IsTrue(File.Exists(themeMetaPath), $"Missing UiTheme.asset.meta at {themeMetaPath}");

            string themeMeta = File.ReadAllText(themeMetaPath);
            Match themeGuidMatch = Regex.Match(themeMeta, @"^guid:\s*([a-f0-9]{32})", RegexOptions.Multiline);
            Assert.IsTrue(themeGuidMatch.Success);
            string themeGuid = themeGuidMatch.Groups[1].Value;

            string uiThemeSoMeta = File.ReadAllText(
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Scripts", "Presentation", "Common", "UiThemeSO.cs.meta"));
            Match scriptGuidMatch = Regex.Match(uiThemeSoMeta, @"^guid:\s*([a-f0-9]{32})", RegexOptions.Multiline);
            Assert.IsTrue(scriptGuidMatch.Success);

            string fontMeta = File.ReadAllText(
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Fonts", "LondrinaSolid-Regular SDF.asset.meta"));
            Match fontGuidMatch = Regex.Match(fontMeta, @"^guid:\s*([a-f0-9]{32})", RegexOptions.Multiline);
            Assert.IsTrue(fontGuidMatch.Success);

            string assetYaml = File.ReadAllText(themeAssetPath);
            Assert.IsTrue(assetYaml.Contains($"guid: {scriptGuidMatch.Groups[1].Value}"), "m_Script must point to UiThemeSO.cs");
            Assert.IsTrue(Regex.IsMatch(assetYaml, $@"_font:\s*\{{fileID:\s*11400000,\s*guid:\s*{fontGuidMatch.Groups[1].Value},\s*type:\s*2\}}"));

            string uiSpritesDir = Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Sprites", "5_Hud", "UI");
            var guidToMetaPath = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string[] pngMetas = Directory.GetFiles(uiSpritesDir, "*.png.meta", SearchOption.TopDirectoryOnly);
            Assert.AreEqual(214, pngMetas.Length, "Expected 214 sprite metas under Sprites/5_Hud/UI");

            for (int i = 0; i < pngMetas.Length; i++)
            {
                string metaText = File.ReadAllText(pngMetas[i]);
                Match g = Regex.Match(metaText, @"^guid:\s*([a-f0-9]{32})", RegexOptions.Multiline);
                Assert.IsTrue(g.Success, $"Missing guid in {pngMetas[i]}");
                Assert.IsTrue(metaText.Contains("textureType: 8"), $"Expected Sprite textureType: 8 in {pngMetas[i]}");
                Assert.IsTrue(metaText.Contains("spriteMode: 1"), $"Expected spriteMode: 1 in {pngMetas[i]}");
                guidToMetaPath[g.Groups[1].Value] = pngMetas[i];
            }

            string[] slicedFields =
            {
                "_modalPanelSprite",
                "_sectionPanelSprite",
                "_insetPanelSprite",
                "_cardNormalSprite",
                "_cardSelectedSprite",
                "_hudPillSprite",
                "_buttonPrimarySprite",
                "_buttonSecondarySprite",
                "_buttonHighlightSprite",
                "_buttonNeutralTintableSprite",
                "_buttonSquareTintableSprite",
                "_buttonSquareSecondarySprite",
                "_progressTrackSprite",
                "_progressFillSprite",
                "_pipEmptySprite",
                "_pipFilledSprite"
            };

            string[] iconFields =
            {
                "_closeIconSprite",
                "_radarBeaconSprite"
            };

            for (int i = 0; i < slicedFields.Length; i++)
            {
                string field = slicedFields[i];
                Match m = Regex.Match(assetYaml, $@"{field}:\s*\{{fileID:\s*21300000,\s*guid:\s*([a-f0-9]{{32}}),\s*type:\s*3\}}");
                Assert.IsTrue(m.Success, $"Missing sprite reference for {field}");
                string guid = m.Groups[1].Value;
                Assert.IsTrue(guidToMetaPath.TryGetValue(guid, out string metaPath), $"Unresolved UI sprite GUID {guid} for {field}");

                string metaText = File.ReadAllText(metaPath);
                Match border = Regex.Match(metaText, @"spriteBorder:\s*\{x:\s*(\d+),\s*y:\s*(\d+),\s*z:\s*(\d+),\s*w:\s*(\d+)\}");
                Assert.IsTrue(border.Success, $"Missing spriteBorder in {metaPath}");
                bool hasPositive =
                    int.Parse(border.Groups[1].Value) > 0 ||
                    int.Parse(border.Groups[2].Value) > 0 ||
                    int.Parse(border.Groups[3].Value) > 0 ||
                    int.Parse(border.Groups[4].Value) > 0;
                Assert.IsTrue(hasPositive, $"Expected non-zero 9-slice border on {metaPath} for {field}");
            }

            for (int i = 0; i < iconFields.Length; i++)
            {
                string field = iconFields[i];
                Match m = Regex.Match(assetYaml, $@"{field}:\s*\{{fileID:\s*21300000,\s*guid:\s*([a-f0-9]{{32}}),\s*type:\s*3\}}");
                Assert.IsTrue(m.Success, $"Missing sprite reference for {field}");
                Assert.IsTrue(guidToMetaPath.ContainsKey(m.Groups[1].Value), $"Unresolved UI sprite GUID for {field}");
            }

            string[] targetsToVerify =
            {
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Prefabs", "GameManager.prefab"),
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Scenes", "Home.unity"),
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Scenes", "MapSelection.unity"),
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Scenes", "GamePlay.unity"),
                Path.Combine(root, "Assets", "ExplorersOfTomorrow", "Scenes", "CreateMap.unity")
            };

            string expectedLine = $"_uiTheme: {{fileID: 11400000, guid: {themeGuid}, type: 2}}";
            for (int i = 0; i < targetsToVerify.Length; i++)
            {
                string yaml = File.ReadAllText(targetsToVerify[i]);
                Assert.IsTrue(yaml.Contains(expectedLine), $"Expected '{expectedLine}' in {targetsToVerify[i]}");
            }
        }
    }
}

