using UnityEngine;

[CreateAssetMenu(fileName = "NewBotData", menuName = "RPG System/Bot Data")]
public class BotSO : ScriptableObject
{
    public string botName = "Yeni Bot";

    [TextArea(2, 4)]
    public string description = "Hata, deðiþtirilmiþ ortam/nesne düzelten bot. Düþman deðildir.";

    public Sprite botIcon;

    public float moveSpeed = 3.5f;

    public float workDuration = 2.5f;
    public float stopDistance = 2.0f;
    public float failWaitDuration = 1.5f;
    public bool returnHomeAfterWork = true;

}
