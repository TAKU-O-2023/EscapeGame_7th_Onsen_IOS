using System.Collections;
using System.Collections.Generic;
using Save;
using Stage;
using Stage.Object;
using UnityEngine;

public class SwapControl : MonoBehaviour
{
    [Header("並び替え対象オブジェクト（クリック可能）")]
    public List<GameObject> sequenceObjects;

    [Header("スロットオブジェクト（表示制御対象）")]
    public List<GameObject> slotObjects;

    [Header("Yを上げるオブジェクト（上のClickNazo配下）")]
    public List<GameObject> yShiftObjects;

    [Header("正しい順序（名前で判定）")]
    public List<string> correctOrder = new List<string>();

    [Header("フラグ設定")]
    public SaveData.SaveFlag completionFlag;
    public int completionFlagValueFirst = 99;
    public int completionFlagValueFinal = 2;

    public SaveData.SaveFlag checkFlag;
    public int checkFlagValue = 2;

    [Header("サウンド")]
    public SoundManager.SOUND_TYPE selectSound;
    public SoundManager.SOUND_TYPE swapSound;
    public SoundManager.SOUND_TYPE correctSound;

    private GameObject firstSelected = null;
    private SaveData saveDataInstance;

    public ObjectBase objectBase;
    public RoomManager roommanager;

    [Header("正解後に移動するルームID（0なら移動なし）")]
    public int moveRoomID = 0;
    public StageManager stageManager;

    private Dictionary<GameObject, float> originalYPositions = new Dictionary<GameObject, float>();

    void OnEnable()
{
    var gm = GameManager.GetInstance();
    if (gm == null || gm.SaveManagerInstance == null)
    {
        Debug.LogWarning("SwapControl: GameManager or SaveManager not ready");
        return;
    }

    saveDataInstance = gm.SaveManagerInstance.SaveDataInstance;
    if (saveDataInstance == null)
    {
        Debug.LogWarning("SwapControl: SaveDataInstance is null");
        return;
    }

    UpdateVisuals();
}

    void Update()
    {
        if (saveDataInstance == null)
{
    var gm = GameManager.GetInstance();
    if (gm != null && gm.SaveManagerInstance != null)
    {
        saveDataInstance = gm.SaveManagerInstance.SaveDataInstance;
        if (saveDataInstance != null) UpdateVisuals();
    }
    return;
}

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject clicked = hit.collider.gameObject;
                if (!sequenceObjects.Contains(clicked)) return;

                SoundManager.GetInstance().Play(selectSound);

                if (firstSelected == null)
                {
                    firstSelected = clicked;
                    ShiftY(clicked, +1f); // 1回目クリックでYアップ
                }
                else if (firstSelected != clicked)
                {
                    ShiftY(firstSelected, 0f); // 前の選択を戻す
                    ShiftY(clicked, 0f);       // 現在クリックも戻す

                    SwapObjects(firstSelected, clicked);
                    SoundManager.GetInstance().Play(swapSound);
                    UpdateVisuals();
                    firstSelected = null;

                    CheckOrder();
                }
                else
                {
                    ShiftY(firstSelected, 0f); // 同じものを2回クリックしたら戻す
                    firstSelected = null;
                }
            }
        }
    }

    void SwapObjects(GameObject a, GameObject b)
    {
        int indexA = sequenceObjects.IndexOf(a);
        int indexB = sequenceObjects.IndexOf(b);

        if (indexA >= 0 && indexB >= 0)
        {
            sequenceObjects[indexA] = b;
            sequenceObjects[indexB] = a;

            Vector3 temp = a.transform.position;
            a.transform.position = b.transform.position;
            b.transform.position = temp;
        }
    }

    void UpdateVisuals()
    {
        bool isCleared = saveDataInstance.GetFlagNum(completionFlag) != 0;

        for (int i = 0; i < slotObjects.Count; i++)
        {
            string visualName = isCleared ? correctOrder[i] : sequenceObjects[i].name.Replace("(Clone)", "");
Debug.Log($"[SwapControl] Slot {i} visualName = {visualName}");

            foreach (Transform child in slotObjects[i].transform)
            {
                child.gameObject.SetActive(false);
            }

            Transform match = slotObjects[i].transform.Find($"Visual_{visualName}");
            if (match != null)
            {
                match.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning($"Visual_{visualName} が Slot_{i + 1} に見つかりません");
            }
        }
    }

    [System.Obsolete]
    void CheckOrder()
    {
        if (checkFlag != SaveData.SaveFlag.NONE &&
            saveDataInstance.GetFlagNum(checkFlag) != checkFlagValue)
        {
            Debug.Log("CheckFlag not satisfied");
            return;
        }

        for (int i = 0; i < correctOrder.Count; i++)
        {
            if (sequenceObjects[i].name.Replace("(Clone)", "") != correctOrder[i])
                return;
        }

        saveDataInstance.SetFlagNum(completionFlag, completionFlagValueFirst);
        SoundManager.GetInstance().Play(correctSound);
        objectBase?.UpdateObject();
        roommanager?.UpdateAllObject();

        StartCoroutine(DelayCoroutine());
    }

    [System.Obsolete]
    IEnumerator DelayCoroutine()
    {
        yield return new WaitForSeconds(1f);

        saveDataInstance.SetFlagNum(completionFlag, completionFlagValueFinal);
        SoundManager.GetInstance().Play(correctSound);
        objectBase?.UpdateObject();
        roommanager?.UpdateAllObject();

        UpdateVisuals();

        if (moveRoomID != 0 && stageManager != null)
        {
            stageManager.EnterRoom(moveRoomID);
        }
    }

    void ShiftY(GameObject clicked, float offset)
    {
        int index = sequenceObjects.IndexOf(clicked);
        if (index < 0 || index >= slotObjects.Count || index >= yShiftObjects.Count) return;

        // sequenceObject
        Vector3 seqPos = sequenceObjects[index].transform.position;
        sequenceObjects[index].transform.position = new Vector3(seqPos.x, GetShiftY(sequenceObjects[index], seqPos.y, offset), seqPos.z);

        // slotObject
        Vector3 slotPos = slotObjects[index].transform.position;
        slotObjects[index].transform.position = new Vector3(slotPos.x, GetShiftY(slotObjects[index], slotPos.y, offset), slotPos.z);

        // yShiftObject（上のClickNazo）
        Vector3 yShiftPos = yShiftObjects[index].transform.position;
        yShiftObjects[index].transform.position = new Vector3(yShiftPos.x, GetShiftY(yShiftObjects[index], yShiftPos.y, offset), yShiftPos.z);
    }

    float GetShiftY(GameObject obj, float currentY, float offset)
    {
        if (!originalYPositions.ContainsKey(obj))
        {
            originalYPositions[obj] = currentY;
        }

        return offset == 0f ? originalYPositions[obj] : originalYPositions[obj] + offset;
    }
}