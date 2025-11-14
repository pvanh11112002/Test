using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class JsonDataService 
{
    // Lấy đường dẫn an toàn để lưu data trên mọi nền tảng
    private static string GetPath(string filename)
    {
        return Path.Combine(Application.persistentDataPath, filename);
    }

    // Phương thức generic để lưu bất kỳ loại data nào
    public static void Save<T>(T data, string filename)
    {
        string path = GetPath(filename);
        try
        {
            string json = JsonUtility.ToJson(data, true); // true để format đẹp
            File.WriteAllText(path, json);
            Debug.Log($"Data saved to {path}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save data to {path}: {e.Message}");
        }
    }
    // Phương thức generic để tải bất kỳ loại data nào
    public static T Load<T>(string filename) where T : new()
    {
        string path = GetPath(filename);
        if (!File.Exists(path))
        {
            Debug.LogWarning($"No file found at {path}. Returning new data.");
            // Trả về một đối tượng mới nếu file không tồn tại
            return new T();
        }

        try
        {
            string json = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(json);
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load data from {path}: {e.Message}");
            // Trả về đối tượng mới nếu file bị hỏng
            return new T();
        }
    }

    // Xóa file data
    public static void Delete(string filename)
    {
        string path = GetPath(filename);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"Deleted data at {path}");
        }
    }
}
