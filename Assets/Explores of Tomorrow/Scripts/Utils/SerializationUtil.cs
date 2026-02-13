using UnityEngine;

namespace Explores_of_Tomorrow.Utils
{
    public class SerializationUtil
    {
        public static void Save(string key, object jsonValue)
        {
            PlayerPrefs.SetString(key, JsonUtility.ToJson(jsonValue));
        }

        public static T Load<T>(string key)
        {
            return JsonUtility.FromJson<T>(PlayerPrefs.GetString(key));
        }
    }
}