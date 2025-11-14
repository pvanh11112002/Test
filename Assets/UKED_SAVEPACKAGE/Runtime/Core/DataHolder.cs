using UnityEngine;

// ScriptableObject này chỉ dùng để làm "proxy"
// cho cửa sổ Editor, giúp dễ dàng hiển thị data
public class DataHolder : ScriptableObject
{
    public PlayerData playerData = new PlayerData();
    public GameData gameData = new GameData();
}
