using System;
using System.IO;
using UnityEngine;

namespace Last90.Core
{
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        private string SavePath => Path.Combine(Application.persistentDataPath, "saves");
        private string GlobalSavePath => Path.Combine(Application.persistentDataPath, "global_save.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (!Directory.Exists(SavePath))
                Directory.CreateDirectory(SavePath);
        }

        public void SaveGame(string slotName, object saveData)
        {
            string json = JsonUtility.ToJson(saveData, true);
            string path = Path.Combine(SavePath, $"{slotName}.json");
            File.WriteAllText(path, json);
            Debug.Log($"Game saved to {path}");
        }

        public T LoadGame<T>(string slotName)
        {
            string path = Path.Combine(SavePath, $"{slotName}.json");
            if (!File.Exists(path))
            {
                Debug.LogWarning($"Save file not found: {path}");
                return default;
            }
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }

        public void SaveGlobal(object globalData)
        {
            string json = JsonUtility.ToJson(globalData, true);
            File.WriteAllText(GlobalSavePath, json);
        }

        public T LoadGlobal<T>()
        {
            if (!File.Exists(GlobalSavePath))
                return default;
            string json = File.ReadAllText(GlobalSavePath);
            return JsonUtility.FromJson<T>(json);
        }

        public bool HasSave(string slotName)
        {
            return File.Exists(Path.Combine(SavePath, $"{slotName}.json"));
        }

        public void DeleteSave(string slotName)
        {
            string path = Path.Combine(SavePath, $"{slotName}.json");
            if (File.Exists(path))
                File.Delete(path);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}