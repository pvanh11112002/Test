using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    // Tên file save
    private const string PLAYER_DATA_FILE = "player.json";
    private const string GAME_DATA_FILE = "game.json";

    // Các đối tượng chứa data runtime
    public PlayerData PlayerData { get; private set; }
    public GameData GameData { get; private set; }

    private void Awake()
    {
        // Thiết lập Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllData(); // Tải data ngay khi khởi tạo
        }
    }

    public void LoadAllData()
    {
        PlayerData = JsonDataService.Load<PlayerData>(PLAYER_DATA_FILE);
        GameData = JsonDataService.Load<GameData>(GAME_DATA_FILE);
    }

    public void SaveAllData()
    {
        JsonDataService.Save(PlayerData, PLAYER_DATA_FILE);
        JsonDataService.Save(GameData, GAME_DATA_FILE);
    }

    private void OnApplicationQuit()
    {
        // Lưu khi thoát game trên PC/Editor
        SaveAllData();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // Lưu khi game bị tạm dừng (ví dụ: nhấn nút home trên mobile)
        if (pauseStatus)
        {
            SaveAllData();
        }
    }
}
