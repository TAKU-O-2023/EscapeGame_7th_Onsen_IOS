using System.Collections;
using System.Collections.Generic;
using Save;
using Stage;
using Stage.Object;
using UnityEngine;

public class ClickControl : MonoBehaviour
{
    [Header("クリックする順序のオブジェクト")]
    public List<GameObject> sequenceObjects;

    [Header("ON/OFF管理するオブジェクト（偶数:オリジナル, 奇数:クリックでアクティブ）")]
    public List<GameObject> sequenceObjectsAll;

    [Header("正しいクリック順")]
    public List<string> correctOrder = new List<string>();

    [Header("フラグ設定")]
    public SaveData.SaveFlag completionFlag;
    public int completionFlagValueFirst = 99;
    public int completionFlagValueFinal = 2;

    public SaveData.SaveFlag checkFlag;
    public int checkFlagValue = 2;

    [Header("クリック時のサウンド")]
    public SoundManager.SOUND_TYPE clickSound;
    public SoundManager.SOUND_TYPE correctSound;

    [SerializeField] private GameObject canvas;

    private List<string> clickedOrder = new List<string>();
    private SaveData saveDataInstance;
    public ObjectBase objectBase;
    public RoomManager roommanager;
    private GameObject currentClickedObject;

    [Header("正解時に移動するルームID（0なら移動しない）")]
    public int moveRoomID = 0;

    [Header("StageManager参照（ルーム移動に使用）")]
    public StageManager stageManager;

    void Start()
    {
        saveDataInstance = GameManager.GetInstance().SaveManagerInstance.SaveDataInstance;

        int flagValue = saveDataInstance.GetFlagNum(completionFlag);
        if (flagValue != 0)
        {
            // 正解済みなら全て非表示
            foreach (var obj in sequenceObjectsAll)
            {
                obj.SetActive(false);
            }
        }
        else
        {
            ResetObjects();
        }
    }

    void ResetObjects()
    {
        clickedOrder.Clear();

        for (int i = 0; i < sequenceObjectsAll.Count; i++)
        {
            bool isOriginal = (i % 2 == 0);
            sequenceObjectsAll[i].SetActive(isOriginal);
        }
    }

    void Update()
    {
        if (saveDataInstance.GetFlagNum(completionFlag) != 0) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                GameObject clickedObject = hit.collider.gameObject;

                if (sequenceObjects.Contains(clickedObject))
                {
                    int index = sequenceObjects.IndexOf(clickedObject);
                    if (index * 2 < sequenceObjectsAll.Count - 1)
                    {
                        sequenceObjectsAll[index * 2].SetActive(false);
                        sequenceObjectsAll[index * 2 + 1].SetActive(true);
                    }

                    clickedOrder.Add(clickedObject.name);
                    currentClickedObject = clickedObject;

                    Debug.Log($"Clicked: {clickedObject.name}");
                    Debug.Log($"ClickedOrder: {string.Join(",", clickedOrder)}");

                    SoundManager.GetInstance().Play(clickSound);

                    if (clickedOrder.Count >= correctOrder.Count)
                    {
                        CheckSequence();
                    }
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (currentClickedObject != null && sequenceObjects.Contains(currentClickedObject))
            {
                int index = sequenceObjects.IndexOf(currentClickedObject);
                if (index * 2 < sequenceObjectsAll.Count - 1)
                {
                    sequenceObjectsAll[index * 2].SetActive(true);
                    sequenceObjectsAll[index * 2 + 1].SetActive(false);
                }
                currentClickedObject = null;
            }
        }
    }

    void CheckSequence()
    {
        if (checkFlag != SaveData.SaveFlag.NONE &&
            saveDataInstance.GetFlagNum(checkFlag) != checkFlagValue)
        {
            clickedOrder.Clear();
            return;
        }

        for (int i = 0; i <= clickedOrder.Count - correctOrder.Count; i++)
        {
            bool correct = true;
            for (int j = 0; j < correctOrder.Count; j++)
            {
                if (clickedOrder[i + j] != correctOrder[j])
                {
                    correct = false;
                    break;
                }
            }

            if (correct)
            {
                ResetObjects();
                UIStateChange();

                saveDataInstance.SetFlagNum(completionFlag, completionFlagValueFirst);
                SoundManager.GetInstance().Play(correctSound);

                objectBase?.UpdateObject();
                roommanager?.UpdateAllObject();

                Debug.Log("Success!");
                StartCoroutine(DelayCoroutine());
                return;
            }
        }
    }

    [System.Obsolete]
    IEnumerator DelayCoroutine()
    {
        Debug.Log("DelayCoroutine started");

        yield return new WaitForSeconds(1f);
        UIStateChange();

        Debug.Log("Setting final flag value");
        saveDataInstance.SetFlagNum(completionFlag, completionFlagValueFinal);

        SoundManager.GetInstance().Play(correctSound);

        if (objectBase != null)
        {
            objectBase.UpdateObject();
        }
        else
        {
            Debug.LogWarning("objectBase is null");
        }

        if (roommanager != null)
        {
            roommanager.UpdateAllObject();
        }
        else
        {
            Debug.LogWarning("roommanager is null");
        }

        if (moveRoomID != 0)
        {
            if (stageManager != null)
            {
                Debug.Log("Entering room: " + moveRoomID);
                stageManager.EnterRoom(moveRoomID);
            }
            else
            {
                Debug.LogWarning("stageManager is null, cannot move to room");
            }
        }

        // ▼ 追加：正解後に全て非表示にする
        foreach (var obj in sequenceObjectsAll)
        {
            obj.SetActive(false);
        }

        Debug.Log("DelayCoroutine finished");
    }

    private void UIStateChange()
    {
        canvas.SetActive(!canvas.activeSelf);
    }
}
