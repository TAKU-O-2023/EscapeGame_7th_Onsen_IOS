// EndingScene.cs（拡張）
using UnityEngine;
using System.Collections.Generic;
using Save;

[CreateAssetMenu(fileName = "EndingScene", menuName = "Ending/Scene")]
public class EndingScene : ScriptableObject
{
    public List<EndingCut> cuts;
    public AnimationClip sceneAnimation; // 各EndingScene固有のアニメーション
    public bool isFinalScene = false;
    public bool playBGM = false;              // ← このSceneでBGMを再生するか
    public AudioClip bgmClip = null;          // ← 任意のBGM（nullなら再生しない）
    [Header("レビュー表示するか")]
    public bool requestReview; // ← これをInspectorでチェックできる

}

[System.Serializable]
public class EndingOption
{
    public string text; // 選択肢の文章
    public string textEn;
    public EndingScene nextScene; // 選ばれたときに進むScene
    public bool requireGameClear1 = false; // GameClear1が1でないと非表示
    public bool requireGameClear2 = false; // GameClear2が1でないと非表示
}

[System.Serializable]
public class EndingCut
{
    public string speaker;
    [TextArea] public string sentence;
    public string speakerEn;
    [TextArea] public string sentenceEn;

    public Sprite background;
    public Sprite characterSprite;
    public Vector2 textPosition = new Vector2(0, -250);
    public Vector2 panelPosition = new Vector2(0, 0);
    public Color panelColor = new Color(0, 0, 0, 0.8f);
    public float delayBeforeNext = 1.0f;
    public bool waitForClick = true;

    public bool hasChoices = false; // 選択肢があるか
    public List<EndingOption> choices; // 選択肢リスト
}