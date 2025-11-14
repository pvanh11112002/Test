using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData 
{
    public string playerName = "New Player";
    public int health = 100;
    public int score = 0;
    public Vector3 lastPosition = Vector3.zero;
}
