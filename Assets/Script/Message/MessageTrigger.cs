using UnityEngine;
using Save;

public class MessageTrigger : MonoBehaviour
{
    [Header("表示対象の言語別メッセージ")]
    [SerializeField] private GameObject messageJa;
    [SerializeField] private GameObject messageEn;
    private bool isMessageShown = false;
    private static MessageTrigger currentlyShownTrigger = null;

    private void Start()
    {
        HideMessage(); // 初期化のみ
    }

    public void ClickAction()
    {
        if (isMessageShown)
        {
            HideMessage();
            currentlyShownTrigger = null;
        }
        else
        {
            if (currentlyShownTrigger != null && currentlyShownTrigger != this)
            {
                currentlyShownTrigger.ForceHideMessage();
            }

            ShowMessage();
            currentlyShownTrigger = this;
        }
    }

    public void ShowMessage()
    {
        var save = GameManager.GetInstance().SaveManagerInstance;
        var lang = save.SaveDataInstance.GetLanguage();

        if (lang == SaveData.LANGUAGE.JAPAN)
        {
            messageJa?.SetActive(true);
            messageEn?.SetActive(false);
        }
        else
        {
            messageJa?.SetActive(false);
            messageEn?.SetActive(true);
        }

        isMessageShown = true;
    }

    private void HideMessage()
    {
        messageJa?.SetActive(false);
        messageEn?.SetActive(false);
        isMessageShown = false;
    }

    public void ForceHideMessage()
    {
        HideMessage();
        if (currentlyShownTrigger == this)
        {
            currentlyShownTrigger = null;
        }
    }

    private void Update()
    {
        if (isMessageShown && Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 500f))
            {
                if (hit.collider != null && hit.collider.CompareTag("Eliminate"))
                {
                    HideMessage();
                    if (currentlyShownTrigger == this)
                    {
                        currentlyShownTrigger = null;
                    }
                }
            }
        }
    }
}