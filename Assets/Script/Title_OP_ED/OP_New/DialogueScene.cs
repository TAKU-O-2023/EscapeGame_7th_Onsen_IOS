using UnityEngine;
using Save;

[CreateAssetMenu(fileName = "DialogueScene", menuName = "Dialogue/Scene")]
public class DialogueScene : ScriptableObject
{
    public DialogueLine[] lines;

    [Header("Fade")]
    public bool useFadeEffect = true;

    [Header("Auto Images After Next")]
    public bool useAutoImages = false;
    public Sprite[] autoImages;
    public float autoImageInterval = 0.5f;
    public float autoFadeDuration = 0.5f;

    [Header("Choices")]
    public bool useChoices = false;

    public SaveData.SaveFlag choiceFlag = SaveData.SaveFlag.NONE;
    public DialogueChoice[] choices;
}

[System.Serializable]
public class DialogueChoice
{
    public string label;
    public string labelEn;

    public int flagValue = 1;
}