using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestWave", menuName = "ScriptableObjects/QuestWaveData")]
public class QuestWaveData : ScriptableObject
{
    public string waveName; // Tên đợt (Ví dụ: Tuần 1)
    public QuestData[] quests = new QuestData[3]; // Đợt này gồm 3 bức tranh
}