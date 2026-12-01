using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Infrastructure
{
    internal sealed class ReflectionTestJsonSerializer : IJsonSerializer
    {
        public string ToJson<T>(T value, bool prettyPrint = false)
        {
            if (value == null)
            {
                return "null";
            }

            var sb = new StringBuilder();
            WriteValue(sb, value);
            return sb.ToString();
        }

        public T FromJson<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return default(T);
            }

            int index = 0;
            object parsed = ParseValue(json, ref index);
            return (T)ConvertValue(parsed, typeof(T));
        }

        private static void WriteValue(StringBuilder sb, object value)
        {
            if (value == null)
            {
                sb.Append("null");
                return;
            }

            if (value is string str)
            {
                WriteString(sb, str);
                return;
            }

            if (value is bool b)
            {
                sb.Append(b ? "true" : "false");
                return;
            }

            if (value is int i)
            {
                sb.Append(i.ToString(CultureInfo.InvariantCulture));
                return;
            }

            if (value is IList list)
            {
                sb.Append('[');
                for (int idx = 0; idx < list.Count; idx++)
                {
                    if (idx > 0)
                    {
                        sb.Append(',');
                    }

                    WriteValue(sb, list[idx]);
                }

                sb.Append(']');
                return;
            }

            sb.Append('{');
            FieldInfo[] fields = value.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int f = 0; f < fields.Length; f++)
            {
                if (f > 0)
                {
                    sb.Append(',');
                }

                WriteString(sb, fields[f].Name);
                sb.Append(':');
                WriteValue(sb, fields[f].GetValue(value));
            }

            sb.Append('}');
        }

        private static void WriteString(StringBuilder sb, string str)
        {
            sb.Append('"');
            for (int i = 0; i < str.Length; i++)
            {
                char c = str[i];
                switch (c)
                {
                    case '"':
                        sb.Append("\\\"");
                        break;
                    case '\\':
                        sb.Append("\\\\");
                        break;
                    case '\n':
                        sb.Append("\\n");
                        break;
                    case '\r':
                        sb.Append("\\r");
                        break;
                    case '\t':
                        sb.Append("\\t");
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }

            sb.Append('"');
        }

        private static object ConvertValue(object raw, Type targetType)
        {
            if (raw == null)
            {
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
            }

            if (targetType == typeof(string))
            {
                return raw.ToString();
            }

            if (targetType == typeof(int))
            {
                return Convert.ToInt32(raw, CultureInfo.InvariantCulture);
            }

            if (targetType == typeof(bool))
            {
                return Convert.ToBoolean(raw, CultureInfo.InvariantCulture);
            }

            if (typeof(IList).IsAssignableFrom(targetType) && raw is List<object> rawList)
            {
                var list = (IList)Activator.CreateInstance(targetType);
                Type elementType = targetType.IsGenericType ? targetType.GetGenericArguments()[0] : typeof(object);
                for (int i = 0; i < rawList.Count; i++)
                {
                    list.Add(ConvertValue(rawList[i], elementType));
                }

                return list;
            }

            if (raw is Dictionary<string, object> dict)
            {
                object instance = Activator.CreateInstance(targetType, nonPublic: true);
                FieldInfo[] fields = targetType.GetFields(BindingFlags.Public | BindingFlags.Instance);
                for (int i = 0; i < fields.Length; i++)
                {
                    if (dict.TryGetValue(fields[i].Name, out object fieldValue))
                    {
                        fields[i].SetValue(instance, ConvertValue(fieldValue, fields[i].FieldType));
                    }
                }

                return instance;
            }

            return null;
        }

        private static object ParseValue(string json, ref int index)
        {
            SkipWhitespace(json, ref index);
            if (index >= json.Length)
            {
                throw new FormatException("Unexpected end of JSON.");
            }

            char c = json[index];
            switch (c)
            {
                case '{':
                    return ParseObject(json, ref index);
                case '[':
                    return ParseArray(json, ref index);
                case '"':
                    return ParseString(json, ref index);
                case 't':
                    ExpectLiteral(json, ref index, "true");
                    return true;
                case 'f':
                    ExpectLiteral(json, ref index, "false");
                    return false;
                case 'n':
                    ExpectLiteral(json, ref index, "null");
                    return null;
                default:
                    return ParseInt(json, ref index);
            }
        }

        private static Dictionary<string, object> ParseObject(string json, ref int index)
        {
            index++; // '{'
            var dict = new Dictionary<string, object>(StringComparer.Ordinal);
            SkipWhitespace(json, ref index);
            if (index < json.Length && json[index] == '}')
            {
                index++;
                return dict;
            }

            while (true)
            {
                SkipWhitespace(json, ref index);
                string key = ParseString(json, ref index);
                SkipWhitespace(json, ref index);
                if (index >= json.Length || json[index] != ':')
                {
                    throw new FormatException("Expected ':' in JSON object.");
                }

                index++;
                object val = ParseValue(json, ref index);
                dict[key] = val;

                SkipWhitespace(json, ref index);
                if (index < json.Length && json[index] == ',')
                {
                    index++;
                    continue;
                }

                if (index < json.Length && json[index] == '}')
                {
                    index++;
                    return dict;
                }

                throw new FormatException("Unterminated JSON object.");
            }
        }

        private static List<object> ParseArray(string json, ref int index)
        {
            index++; // '['
            var list = new List<object>();
            SkipWhitespace(json, ref index);
            if (index < json.Length && json[index] == ']')
            {
                index++;
                return list;
            }

            while (true)
            {
                list.Add(ParseValue(json, ref index));
                SkipWhitespace(json, ref index);
                if (index < json.Length && json[index] == ',')
                {
                    index++;
                    continue;
                }

                if (index < json.Length && json[index] == ']')
                {
                    index++;
                    return list;
                }

                throw new FormatException("Unterminated JSON array.");
            }
        }

        private static string ParseString(string json, ref int index)
        {
            if (index >= json.Length || json[index] != '"')
            {
                throw new FormatException("Expected '\"'.");
            }

            index++;
            var sb = new StringBuilder();
            while (index < json.Length)
            {
                char c = json[index++];
                if (c == '"')
                {
                    return sb.ToString();
                }

                if (c == '\\' && index < json.Length)
                {
                    char esc = json[index++];
                    switch (esc)
                    {
                        case '"':
                        case '\\':
                        case '/':
                            sb.Append(esc);
                            break;
                        case 'n':
                            sb.Append('\n');
                            break;
                        case 'r':
                            sb.Append('\r');
                            break;
                        case 't':
                            sb.Append('\t');
                            break;
                        default:
                            sb.Append(esc);
                            break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }

            throw new FormatException("Unterminated JSON string.");
        }

        private static int ParseInt(string json, ref int index)
        {
            int start = index;
            if (json[index] == '-')
            {
                index++;
            }

            while (index < json.Length && char.IsDigit(json[index]))
            {
                index++;
            }

            string token = json.Substring(start, index - start);
            return int.Parse(token, CultureInfo.InvariantCulture);
        }

        private static void ExpectLiteral(string json, ref int index, string literal)
        {
            if (index + literal.Length > json.Length ||
                !string.Equals(json.Substring(index, literal.Length), literal, StringComparison.Ordinal))
            {
                throw new FormatException($"Expected '{literal}'.");
            }

            index += literal.Length;
        }

        private static void SkipWhitespace(string json, ref int index)
        {
            while (index < json.Length && char.IsWhiteSpace(json[index]))
            {
                index++;
            }
        }
    }

    [TestFixture]
    public sealed class JsonPersistenceTests
    {
        private string _tempDir;
        private IJsonSerializer _serializer;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "EoT_InfraTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _serializer = new ReflectionTestJsonSerializer();
        }

        [TearDown]
        public void TearDown()
        {
            if (!string.IsNullOrEmpty(_tempDir) && Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Test]
        public void MapRepository_SavesLoadsListsDeletesAndSanitizesIds()
        {
            var builtInMaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["starter-1"] = _serializer.ToJson(new MapDataDto
                {
                    MapId = "starter-1",
                    DisplayName = "Starter Meadow",
                    Width = 2,
                    Height = 2,
                    Tiles = new List<TileDataDto>
                    {
                        new TileDataDto { X = 0, Y = 0, TileType = (int)TileType.Prize },
                        new TileDataDto { X = 1, Y = 0, TileType = (int)TileType.Normal }
                    }
                })
            };

            string mapsDir = Path.Combine(_tempDir, "Maps");
            var repo = new JsonFileMapRepository(
                mapsDir,
                _serializer,
                id => builtInMaps.TryGetValue(id, out string json) ? json : null,
                new[] { "starter-1" });

            Assert.IsFalse(repo.TryLoadMap("missing-map", out _));

            // Save custom map with unsafe path chars.
            var custom = new MapDataDto
            {
                MapId = "../desert_site",
                DisplayName = "Desert Site",
                Width = 2,
                Height = 2,
                HasExplicitSpawn = true,
                SpawnX = 0,
                SpawnY = 1,
                Tiles = new List<TileDataDto>
                {
                    new TileDataDto { X = 0, Y = 0, TileType = (int)TileType.Prize, ArtifactId = "trex-femur" },
                    new TileDataDto { X = 0, Y = 1, TileType = (int)TileType.Normal }
                }
            };

            repo.SaveMap(custom);
            string sanitizedId = JsonFileMapRepository.SanitizeMapId("../desert_site");
            Assert.AreEqual("desert_site", sanitizedId);
            Assert.IsTrue(File.Exists(Path.Combine(mapsDir, "desert_site.json")));

            Assert.IsTrue(repo.TryLoadMap("desert_site", out MapDataDto loaded));
            Assert.AreEqual("Desert Site", loaded.DisplayName);
            Assert.AreEqual(1, loaded.SpawnY);
            Assert.AreEqual("trex-femur", loaded.Tiles[0].ArtifactId);

            IReadOnlyList<MapSummaryDto> list = repo.ListMaps();
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual("Desert Site", list[0].DisplayName);
            Assert.IsFalse(list[0].IsBuiltIn);
            Assert.AreEqual("Starter Meadow", list[1].DisplayName);
            Assert.IsTrue(list[1].IsBuiltIn);

            Assert.IsFalse(repo.DeleteMap("starter-1"));
            Assert.IsTrue(repo.DeleteMap("desert_site"));
            Assert.IsFalse(repo.TryLoadMap("desert_site", out _));
        }

        [Test]
        public void MapRepository_HandlesCorruptFilesAndMigratesLegacyDefaultMap()
        {
            string mapsDir = Path.Combine(_tempDir, "Maps");
            Directory.CreateDirectory(mapsDir);
            File.WriteAllText(Path.Combine(mapsDir, "broken.json"), "{ invalid json !!!");

            string legacyJson = "{\"sizeX\":2,\"sizeY\":1,\"tiles\":[{\"id\":1,\"locX\":0,\"locY\":0},{\"id\":4,\"locX\":1,\"locY\":0}]}";
            var warnings = new List<string>();

            var repo = new JsonFileMapRepository(
                mapsDir,
                _serializer,
                legacyDefaultMapLoader: () =>
                    LegacyMapMigration.TryConvertFromLegacyJson(legacyJson, _serializer, out MapDataDto migrated)
                        ? migrated
                        : null,
                logWarning: warnings.Add);

            Assert.IsFalse(repo.TryLoadMap("broken", out _));
            Assert.AreEqual(1, warnings.Count);

            Assert.IsTrue(repo.TryLoadMap("map", out MapDataDto migratedMap));
            Assert.AreEqual(2, migratedMap.Width);
            Assert.AreEqual(1, migratedMap.Height);
            Assert.AreEqual((int)TileType.Prize, migratedMap.Tiles[1].TileType);
            Assert.IsTrue(File.Exists(Path.Combine(mapsDir, "map.json")));
        }

        [Test]
        public void ProgressRepository_SavesLoadsAndRecoversFromCorruptJson()
        {
            string progressPath = Path.Combine(_tempDir, "player_progress.json");
            var warnings = new List<string>();
            var repo = new JsonPlayerProgressRepository(progressPath, _serializer, warnings.Add);

            PlayerProgressDto empty = repo.Load();
            Assert.IsNotNull(empty);
            Assert.AreEqual(0, empty.GemsBalance);

            var toSave = new PlayerProgressDto
            {
                GemsBalance = 75,
                BonesCount = 3,
                DiscoveredArtifacts = new List<JournalEntryDto>
                {
                    new JournalEntryDto { ArtifactId = "trex-femur", DiscoveryCount = 2 }
                },
                CompletedMapIds = new List<string> { "starter-1" }
            };

            repo.Save(toSave);
            PlayerProgressDto loaded = repo.Load();
            Assert.AreEqual(75, loaded.GemsBalance);
            Assert.AreEqual(3, loaded.BonesCount);
            Assert.AreEqual(1, loaded.DiscoveredArtifacts.Count);
            Assert.AreEqual("trex-femur", loaded.DiscoveredArtifacts[0].ArtifactId);
            Assert.AreEqual(2, loaded.DiscoveredArtifacts[0].DiscoveryCount);
            Assert.AreEqual("starter-1", loaded.CompletedMapIds[0]);

            File.WriteAllText(progressPath, "{ bad json");
            PlayerProgressDto recovered = repo.Load();
            Assert.IsNotNull(recovered);
            Assert.AreEqual(0, recovered.GemsBalance);
            Assert.AreEqual(1, warnings.Count);
        }
    }
}

