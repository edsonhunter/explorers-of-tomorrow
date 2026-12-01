using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Persistence
{
    /// <summary>
    /// <see cref="IJsonSerializer"/> implementation backed by Unity's <see cref="JsonUtility"/>.
    /// </summary>
    public sealed class UnityJsonSerializer : IJsonSerializer
    {
        public string ToJson<T>(T value, bool prettyPrint = false)
        {
            return JsonUtility.ToJson(value, prettyPrint);
        }

        public T FromJson<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return default(T);
            }

            return JsonUtility.FromJson<T>(json);
        }
    }
}

