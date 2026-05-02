using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea] public string sentence;

    public string speakerEn;
    [TextArea] public string sentenceEn;

    public Sprite background;
    public Color textColor = Color.white;
}