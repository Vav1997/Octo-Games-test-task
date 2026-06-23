using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;


public class LocalDataService
{
    public static void SaveData<T>(T data) where T : new() {
        string jsonData = JsonConvert.SerializeObject(data);
        string encodedData = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonData));

        string key = typeof(T).Name + "Data";
        PlayerPrefs.SetString(key, encodedData);
        PlayerPrefs.Save();
    }

    public static T LoadData<T>() where T : new() {
        string key = typeof(T).Name + "Data";
        string encodedData = PlayerPrefs.GetString(key, "");

        if(!string.IsNullOrEmpty(encodedData)) {
            string jsonData = Encoding.UTF8.GetString(Convert.FromBase64String(encodedData));
            T loadedData = JsonConvert.DeserializeObject<T>(jsonData);
            return loadedData;
        }
        else {
            Debug.LogWarning($"No saved data found for key '{key}', creating new one");
            T newData = new T();
            SaveData<T>(newData);
            return newData;
        }
    }

    public static bool TryLoadData<T>(out T data) where T : new() {
        string key = typeof(T).Name + "Data";
        string encodedData = PlayerPrefs.GetString(key, "");

        if(!string.IsNullOrEmpty(encodedData)) {
            string jsonData = Encoding.UTF8.GetString(Convert.FromBase64String(encodedData));
            data = JsonConvert.DeserializeObject<T>(jsonData);
            return true; // data was successfully loaded
        }
        else {
            Debug.LogWarning($"No saved data found for key '{key}', creating new one");
            data = new T();
            SaveData<T>(data);
            return false; // no saved data, created new one
        }
    }

    public static void DeleteData<T>() {
        string key = typeof(T).Name + "Data";
        if(PlayerPrefs.HasKey(key)) {
            PlayerPrefs.DeleteKey(key);
            Debug.LogWarning($"Deleted key '{key}'");
        }
        else {
            Debug.LogError($"Tried to delete not existing key '{key}'");
        }
    }


    public static T LoadJsonData<T>(string fileName) where T : class {
        TextAsset jsonFile = Resources.Load<TextAsset>(fileName);
        if(jsonFile == null) {
            Debug.LogError($" ${fileName} json not found in Resources!");
            return null;
        }

        T jsonData = JsonConvert.DeserializeObject<T>(jsonFile.text);

        if(jsonData == null) {
            Debug.LogError($"Failed to parse {jsonFile}");
            return null;
        }

        return jsonData;
    }

    public static async Task<T> LoadJsonDataAsync<T>(string fileName) where T : class {
        ResourceRequest request = Resources.LoadAsync<TextAsset>(fileName);
        await request;

        TextAsset json = request.asset as TextAsset;
        if(json == null) {
            Debug.LogError($"File {fileName} not found!");
            return null;
        }

        return JsonConvert.DeserializeObject<T>(json.text);
    }

    public static T LoadJsonFromFile<T>(string filePath) where T : class {
        if(!File.Exists(filePath)) {
            Debug.LogError($"File not found at path: {filePath}");
            return null;
        }

        try {
            string jsonContent = File.ReadAllText(filePath);
            T jsonData = JsonConvert.DeserializeObject<T>(jsonContent);

            if(jsonData == null) {
                Debug.LogError($"Failed to parse JSON from file: {filePath}");
                return null;
            }

            return jsonData;
        }
        catch(Exception exception) {
            Debug.LogError($"Error reading file {filePath}: {exception.Message}");
            return null;
        }
    }
}