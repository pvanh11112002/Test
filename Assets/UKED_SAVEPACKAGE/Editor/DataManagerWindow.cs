using UnityEditor;
using UnityEngine;
using System.IO; // Cần cho Directory, Path

public class DataManagerWindow : EditorWindow
{
    // Tên file save (phải khớp với SaveManager)
    private const string PLAYER_DATA_FILE = "player.json";
    private const string GAME_DATA_FILE = "game.json";

    // Đường dẫn để lưu trữ proxy ScriptableObject
    private const string DATA_HOLDER_PATH = "Assets/Editor/DataHolder.asset";

    private DataHolder _dataHolder;
    private SerializedObject _serializedDataHolder;

    [MenuItem("Tools/My Game/Data Manager")]
    public static void ShowWindow()
    {
        GetWindow<DataManagerWindow>("Data Manager");
    }

    private void OnEnable()
    {
        // Tải hoặc tạo ScriptableObject proxy
        _dataHolder = AssetDatabase.LoadAssetAtPath<DataHolder>(DATA_HOLDER_PATH);

        if (_dataHolder == null)
        {
            // Nếu chưa có, tạo mới
            _dataHolder = ScriptableObject.CreateInstance<DataHolder>();

            // Đảm bảo thư mục "Assets/Editor" tồn tại
            if (!Directory.Exists("Assets/Editor"))
            {
                Directory.CreateDirectory("Assets/Editor");
            }

            AssetDatabase.CreateAsset(_dataHolder, DATA_HOLDER_PATH);
            AssetDatabase.SaveAssets();
        }

        // Tạo một SerializedObject từ DataHolder
        // Đây là cách để EditorWindow "vẽ" các trường public
        _serializedDataHolder = new SerializedObject(_dataHolder);
    }

    private void OnGUI()
    {
        if (_serializedDataHolder == null) OnEnable();

        _serializedDataHolder.Update(); // Luôn gọi trước khi vẽ

        // Vẽ các trường data một cách tự động
        EditorGUILayout.PropertyField(_serializedDataHolder.FindProperty("playerData"), true);
        EditorGUILayout.PropertyField(_serializedDataHolder.FindProperty("gameData"), true);

        // Áp dụng các thay đổi (nếu người dùng sửa trong UI)
        _serializedDataHolder.ApplyModifiedProperties();

        EditorGUILayout.Space(20);
        EditorGUILayout.LabelField("Editor Actions", EditorStyles.boldLabel);

        // Nút Save (Lưu data từ cửa sổ này ra file)
        if (GUILayout.Button("Save Data (to Disk)"))
        {
            JsonDataService.Save(_dataHolder.playerData, PLAYER_DATA_FILE);
            JsonDataService.Save(_dataHolder.gameData, GAME_DATA_FILE);
            Debug.Log("Editor: Đã lưu data từ Editor ra disk!");
            EditorUtility.DisplayDialog("Data Manager", "Đã lưu data ra disk!", "OK");
        }

        // Nút Load (Tải data từ file lên cửa sổ này)
        if (GUILayout.Button("Load Data (from Disk)"))
        {
            _dataHolder.playerData = JsonDataService.Load<PlayerData>(PLAYER_DATA_FILE);
            _dataHolder.gameData = JsonDataService.Load<GameData>(GAME_DATA_FILE);
            _serializedDataHolder.Update(); // Cập nhật UI sau khi load
            Debug.Log("Editor: Đã tải data từ disk lên Editor!");
        }

        // Nút Delete (Xóa file save trên disk)
        if (GUILayout.Button("Delete Data (from Disk)"))
        {
            if (EditorUtility.DisplayDialog("Xác nhận", "Bạn có chắc muốn xóa file save trên disk không? (Không thể hoàn tác)", "Xóa", "Hủy"))
            {
                JsonDataService.Delete(PLAYER_DATA_FILE);
                JsonDataService.Delete(GAME_DATA_FILE);

                // Reset data trong editor
                _dataHolder.playerData = new PlayerData();
                _dataHolder.gameData = new GameData();
                _serializedDataHolder.Update();
                Debug.Log("Editor: Đã xóa file save trên disk.");
            }
        }
    }
}
