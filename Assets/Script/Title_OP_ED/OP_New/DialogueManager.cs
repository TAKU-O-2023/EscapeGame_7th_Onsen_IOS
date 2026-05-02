using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Save;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Components")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Image backgroundImage;
    public Button nextButton;
    public Button languageSwitchButton;
    public TextMeshProUGUI nextButtonText;
    public CanvasGroup backgroundCanvasGroup;

    [Header("Choices UI")]
    public GameObject choicesPanel;                 // 非アクティブで置いておく
    public Transform choicesRoot;                   // ボタンを並べる親
    public Button choiceButtonPrefab;               // TextMeshProUGUI を子に持つボタンPrefab

    [Header("Dialogue Scenes")]
    public List<DialogueScene> dialogueScenes;

    private int currentSceneIndex = 0;
    private DialogueScene currentScene;
    private int currentLine = 0;
    private bool isTyping = false;

    private bool isAutoPlaying = false;
    private Coroutine autoPlayCoroutine;

    public enum Language { JAPANESE, ENGLISH }
    private Language currentLanguage = Language.JAPANESE;

    private SaveData saveDataInstance;

    void Start()
{
    var gm = GameManager.GetInstance();
if (gm != null)
{
    saveDataInstance = gm.SaveManagerInstance.SaveDataInstance;
}
else
{
    var dummy = GameManagerDammy.GetInstance();
    if (dummy != null)
        saveDataInstance = dummy.SaveManagerInstance.SaveDataInstance;
}

    // 必須チェック
    if (nextButton == null)
    {
        Debug.LogError("nextButton is null InspectorでNext Buttonを入れて");
        enabled = false;
        return;
    }
    if (languageSwitchButton == null)
    {
        Debug.LogError("languageSwitchButton is null InspectorでLanguage Buttonを入れて");
        enabled = false;
        return;
    }
    if (nameText == null || dialogueText == null || backgroundImage == null || nextButtonText == null || backgroundCanvasGroup == null)
    {
        Debug.LogError("UI参照がどれかnull Inspectorを全部確認して");
        enabled = false;
        return;
    }

    nextButton.onClick.AddListener(NextLine);
    languageSwitchButton.onClick.AddListener(SwitchLanguage);

    // 選択肢は使う時だけでOK
    if (choicesPanel != null) choicesPanel.SetActive(false);

    // リストと0番チェック
    if (dialogueScenes == null || dialogueScenes.Count == 0)
    {
        Debug.LogError("dialogueScenesが空");
        enabled = false;
        return;
    }

    LoadSceneByIndex(0);
}

    void LoadSceneByIndex(int index)
    {
        StopAutoPlay();

        if (index >= 0 && index < dialogueScenes.Count)
        {
            currentScene = dialogueScenes[index];
            currentSceneIndex = index;
            currentLine = 0;

            HideChoices();

            ShowLine();
        }
    }

    void ShowLine()
    {
        nextButton.gameObject.SetActive(false);
        StopAllCoroutines();

        var line = currentScene.lines[currentLine];

        string speaker = (currentLanguage == Language.ENGLISH) ? line.speakerEn : line.speaker;
        string sentence = (currentLanguage == Language.ENGLISH) ? line.sentenceEn : line.sentence;

        nameText.text = speaker;
        dialogueText.color = line.textColor;
        nextButtonText.color = line.textColor;

        if (currentScene.useFadeEffect)
        {
            StartCoroutine(FadeInBackground(line.background));
        }
        else
        {
            backgroundImage.sprite = line.background;
            backgroundCanvasGroup.alpha = 1f;
        }

        StartCoroutine(TypeSentence(sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.03f);
        }

        isTyping = false;
        nextButton.gameObject.SetActive(true);
    }

    public void NextLine()
    {
        if (isAutoPlaying) return;

        if (isTyping)
        {
            StopAllCoroutines();

            var line = currentScene.lines[currentLine];
            string sentence = (currentLanguage == Language.ENGLISH) ? line.sentenceEn : line.sentence;

            dialogueText.text = sentence;
            isTyping = false;
            nextButton.gameObject.SetActive(true);
            return;
        }

        currentLine++;

        if (currentLine < currentScene.lines.Length)
        {
            ShowLine();
            return;
        }

        // ここからシーン終端処理

        // 選択肢があるなら選択肢を出す
        if (currentScene.useChoices && currentScene.choices != null && currentScene.choices.Length > 0)
        {
            ShowChoices();
            return;
        }

        // 自動画像があるなら再生してから次シーンへ
        if (currentScene.useAutoImages && currentScene.autoImages != null && currentScene.autoImages.Length > 0)
        {
            autoPlayCoroutine = StartCoroutine(AutoImagesThenNextScene());
            return;
        }

        // 何も無ければ普通に次へ
        GoNextSceneOrMain();
    }

    private IEnumerator AutoImagesThenNextScene()
    {
        isAutoPlaying = true;

        nextButton.gameObject.SetActive(false);
        HideChoices();

        float interval = Mathf.Max(0.01f, currentScene.autoImageInterval);

        for (int i = 0; i < currentScene.autoImages.Length; i++)
        {
            var spr = currentScene.autoImages[i];
            if (spr == null) continue;

            if (currentScene.useFadeEffect)
            {
                yield return StartCoroutine(FadeInBackground(spr, currentScene.autoFadeDuration));
            }
            else
            {
                backgroundImage.sprite = spr;
                backgroundCanvasGroup.alpha = 1f;
            }

            yield return new WaitForSeconds(interval);
        }

        isAutoPlaying = false;
        autoPlayCoroutine = null;

        GoNextSceneOrMain();
    }

    private void GoNextSceneOrMain()
    {
        int nextIndex = currentSceneIndex + 1;
        if (nextIndex < dialogueScenes.Count)
        {
            LoadSceneByIndex(nextIndex);
        }
        else
        {
            Debug.Log("すべての会話が終了しました。メインシーンへ遷移します。");
            SceneManager.LoadScene("main_Backup");
        }
    }

    private IEnumerator FadeInBackground(Sprite newSprite, float duration = 0.5f)
    {
        backgroundCanvasGroup.alpha = 0f;
        backgroundImage.sprite = newSprite;

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            backgroundCanvasGroup.alpha = Mathf.Clamp01(timer / duration);
            yield return null;
        }
    }

    private void SwitchLanguage()
    {
        currentLanguage = (currentLanguage == Language.JAPANESE) ? Language.ENGLISH : Language.JAPANESE;

        // 選択肢表示中なら選択肢も再生成
        if (choicesPanel != null && choicesPanel.activeSelf)
        {
            ShowChoices();
            languageSwitchButton.GetComponentInChildren<TextMeshProUGUI>().text =
                (currentLanguage == Language.JAPANESE) ? "English" : "Japan";
            return;
        }

        ShowLine();

        languageSwitchButton.GetComponentInChildren<TextMeshProUGUI>().text =
            (currentLanguage == Language.JAPANESE) ? "English" : "Japan";
    }

    private void StopAutoPlay()
    {
        isAutoPlaying = false;

        if (autoPlayCoroutine != null)
        {
            StopCoroutine(autoPlayCoroutine);
            autoPlayCoroutine = null;
        }
    }

    private void HideChoices()
    {
        if (choicesPanel == null) return;

        choicesPanel.SetActive(false);

        if (choicesRoot != null)
        {
            for (int i = choicesRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(choicesRoot.GetChild(i).gameObject);
            }
        }
    }

    private void ShowChoices()
    {
        if (choicesPanel == null) return;
        if (choicesRoot == null) return;
        if (choiceButtonPrefab == null) return;

        HideChoices();
        choicesPanel.SetActive(true);
        nextButton.gameObject.SetActive(false);

        for (int i = 0; i < currentScene.choices.Length; i++)
        {
            int idx = i;
            var opt = currentScene.choices[idx];

            var btn = Instantiate(choiceButtonPrefab, choicesRoot);

            var tmp = btn.GetComponentInChildren<TextMeshProUGUI>(true);
            if (tmp != null)
            {
                tmp.text = (currentLanguage == Language.ENGLISH) ? opt.labelEn : opt.label;
            }

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnChoose(idx));
        }
    }

    private void OnChoose(int index)
{
    if (currentScene == null) return;
    if (currentScene.choices == null) return;
    if (index < 0 || index >= currentScene.choices.Length) return;

    var opt = currentScene.choices[index];

    if (currentScene.choiceFlag != SaveData.SaveFlag.NONE && saveDataInstance != null)
    {
        saveDataInstance.SetFlagNum(currentScene.choiceFlag, opt.flagValue);

        var gm = GameManager.GetInstance();
        if (gm != null && gm.SaveManagerInstance != null)
        {
            gm.SaveManagerInstance.Save(); // ここで確実に書き込み
        }

        var dummy = GameManagerDammy.GetInstance();
        if (gm == null && dummy != null && dummy.SaveManagerInstance != null)
        {
            dummy.SaveManagerInstance.Save(); // dummy側で動いているならこちら
        }
    }

    HideChoices();

    if (currentScene.useAutoImages && currentScene.autoImages != null && currentScene.autoImages.Length > 0)
    {
        autoPlayCoroutine = StartCoroutine(AutoImagesThenNextScene());
        return;
    }

    GoNextSceneOrMain();
}
}