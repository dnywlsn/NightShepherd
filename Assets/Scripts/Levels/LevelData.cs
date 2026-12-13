using UnityEngine;

// Numbers of one level. Change them in the Inspector, no code needed.
[CreateAssetMenu(fileName = "LevelData", menuName = "NightShepherd/Level Data")]
public class LevelData : ScriptableObject
{
    public int number = 1;
    public float nightLength = 60f;       // seconds until dawn
    public int sheepToWin = 2;            // sheep that must survive
    public float enemySpeedMultiplier = 1f;
    public string nextScene = "";         // empty = last level
    public float lanternDrain = 3f;
}
