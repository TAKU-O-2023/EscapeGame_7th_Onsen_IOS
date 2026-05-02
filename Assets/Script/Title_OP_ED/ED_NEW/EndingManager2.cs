// EndingManager.cs（言語切替対応）
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Save;

public class EndingManager2 : MonoBehaviour
{
    public List<EndingScene> endingScenes;
    public Image backgroundImage;
    public Image characterImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public RectTransform dialogueTextTransform;
    public RectTransform dialogPanelTransform;
    public Image dialogPanelImage;
    public CanvasGroup backgroundCanvasGroup;
    public Button nextButton;
    public Animator sceneAnimator;

    public GameObject choicesPanel;
    public List<Button> choiceButtons;

    public Button languageSwitchButton;
    public TextMeshProUGUI languageButtonText;

    private int currentSceneIndex = 0;
    private int currentCutIndex = 0;
    private EndingScene currentEnding;
    private bool isWaiting = false;
    private bool isJapanese = true;

    public AudioSource bgmAudioSource;

    void Start()
    {
        nextButton.onClick.AddListener(NextCut);
        languageSwitchButton.onClick.AddListener(SwitchLanguage);
        UpdateLanguageButtonLabel();
        LoadSceneByIndex(0);
    }

    void SwitchLanguage()
    {
        isJapanese = !isJapanese;
        UpdateLanguageButtonLabel();
        ShowCurrentCut();
    }

    void UpdateLanguageButtonLabel()
    {
        languageButtonText.text = isJapanese ? "English" : "Japan";
    }

    void LoadSceneByIndex(int index)
    {
        if (index >= 0 && index < endingScenes.Count)
        {
            currentEnding = endingScenes[index];
            currentSceneIndex = index;
            currentCutIndex = 0;

            PlaySceneBGMIfNeeded();

            if (currentEnding.sceneAnimation != null && sceneAnimator != null)
            {
                sceneAnimator.Play(currentEnding.sceneAnimation.name);
            }

            StartCoroutine(ShowCut());
        }
    }

    IEnumerator ShowCut()
    {
        isWaiting = false;
        nextButton.gameObject.SetActive(false);

        var cut = currentEnding.cuts[currentCutIndex];
        nameText.text = isJapanese ? cut.speaker : cut.speakerEn;
        dialogueText.text = "";
        dialogueTextTransform.anchoredPosition = cut.textPosition;
        dialogPanelTransform.anchoredPosition = cut.panelPosition;
        dialogPanelImage.color = cut.panelColor;

        characterImage.sprite = cut.characterSprite;
        characterImage.gameObject.SetActive(cut.characterSprite != null);

        StartCoroutine(FadeInBackground(cut.background));
        StartCoroutine(ShowTextAndWait(cut));

        if (cut.hasChoices && cut.choices != null && cut.choices.Count > 0)
        {
            ShowChoices(cut.choices);
            yield break;
        }
    }

    void ShowCurrentCut()
    {
        StopAllCoroutines();
        StartCoroutine(ShowCut());
    }

    IEnumerator FadeInBackground(Sprite newSprite, float duration = 0.5f)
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

    IEnumerator ShowTextAndWait(EndingCut cut)
    {
        yield return new WaitForSeconds(0.5f);

        string sentence = isJapanese ? cut.sentence : cut.sentenceEn;

        foreach (char c in sentence)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.03f);
        }

        if (cut.waitForClick)
        {
            nextButton.gameObject.SetActive(true);
            isWaiting = true;
        }
        else
        {
            yield return new WaitForSeconds(cut.delayBeforeNext);
            NextCut();
        }
    }

    public void NextCut()
    {
        if (!isWaiting && currentEnding.cuts[currentCutIndex].waitForClick)
            return;

        currentCutIndex++;

        if (currentCutIndex < currentEnding.cuts.Count)
        {
            StartCoroutine(ShowCut());
        }
        else
        {
            if (currentEnding.isFinalScene)
            {
                if (currentEnding.requestReview)
                {
                    StartCoroutine(InAppReviewManager.RequestReview());
                }
                SceneManager.LoadScene("title");
            }
            else if (currentSceneIndex >= 0 && currentSceneIndex + 1 < endingScenes.Count)
            {
                LoadSceneByIndex(currentSceneIndex + 1);
            }
            else
            {
                SceneManager.LoadScene("title");
            }
        }
    }

    void ShowChoices(List<EndingOption> options)
    {
        choicesPanel.SetActive(true);

        int gameClear1 = PlayerPrefs.GetInt("GameClear1", 0);
        int gameClear2 = PlayerPrefs.GetInt("GameClear2", 0);
        int displayIndex = 0;

        for (int i = 0; i < options.Count && displayIndex < choiceButtons.Count; i++)
        {
            var option = options[i];
            bool show = true;

            if (option.requireGameClear1 && gameClear1 != 1) show = false;
            if (option.requireGameClear2 && gameClear2 != 1) show = false;

            if (show)
            {
                int capturedIndex = i;
                choiceButtons[displayIndex].gameObject.SetActive(true);
                choiceButtons[displayIndex].GetComponentInChildren<TextMeshProUGUI>().text = isJapanese ? option.text : option.textEn;
                choiceButtons[displayIndex].onClick.RemoveAllListeners();
                choiceButtons[displayIndex].onClick.AddListener(() =>
                {
                    choicesPanel.SetActive(false);
                    LoadSceneFromChoice(option.nextScene);
                });
                displayIndex++;
            }
        }

        for (int i = displayIndex; i < choiceButtons.Count; i++)
        {
            choiceButtons[i].gameObject.SetActive(false);
        }
    }

    void LoadSceneFromChoice(EndingScene nextScene)
    {
        if (nextScene != null)
        {
            currentEnding = nextScene;
            currentCutIndex = 0;

            int index = endingScenes.IndexOf(nextScene);
            currentSceneIndex = (index >= 0) ? index : -1;

            PlaySceneBGMIfNeeded();

            if (currentEnding.sceneAnimation != null && sceneAnimator != null)
            {
                sceneAnimator.Play(currentEnding.sceneAnimation.name);
            }

            StartCoroutine(ShowCut());
        }
    }

    void PlaySceneBGMIfNeeded()
    {
        if (currentEnding.playBGM && currentEnding.bgmClip != null)
        {
            float volume = PlayerPrefs.GetFloat("BGMvalue", 0.5f);
            bgmAudioSource.volume = volume;
            bgmAudioSource.clip = currentEnding.bgmClip;
            bgmAudioSource.loop = false;
            bgmAudioSource.Play();
        }
    }
}
