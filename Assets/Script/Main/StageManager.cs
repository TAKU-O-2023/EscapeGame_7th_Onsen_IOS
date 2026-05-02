using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Save;
using Stage.Object;
using UnityEngine.UI;
using ObjectAssets;

namespace Stage
{
    /// <summary>
    /// ステージ全体を管理
    /// ステージ内のルームの管理をする
    /// </summary>
    public class StageManager : MonoBehaviour
    {
        /// <summary>
        /// アイテム/素材ゲットUI
        /// </summary>
        [SerializeField] private GameObject _noticeIngredients;
        [SerializeField] private GameObject _noticeItem;

        /// 移動表示に関連するオブジェクト（今は未使用だが残しておく）
        [SerializeField] private GameObject[] _maskObject;
        [SerializeField] private Button[] _teleportPlacesButton;

        /// <summary>
        /// ルーム一覧
        /// </summary>
        private Dictionary<int, RoomManager> _roomList = new Dictionary<int, RoomManager>();

        private SaveData _saveData;

        /// <summary>
        /// ルーム入室
        /// </summary>
        public Action<int> OnEnterRoom;

        /// <summary>
        /// アイテム更新
        /// </summary>
        public Action OnUpdateItem;

        /// <summary>
        /// 食材更新
        /// </summary>
        public Action OnUpdateFood;

        // パーティクルシステム
        [SerializeField] private GameObject[] _particleSystem;

        // キャンバス
        [SerializeField] private GameObject canvas;

        // クリック可否
        private bool _clickCheck = true;

        // サウンド関数
        public SoundManager soundManager;

        // ルーム入室演出 ScriptableObject
        [SerializeField] private RoomEnterEffect[] roomEnterEffects;
private List<GameObject> _activeEnterRoomObjects = new List<GameObject>();

[System.Serializable]
public class RoomEnterActiveSetting
{
    public int roomID;
    public string[] activatePaths;
// 追加分だけ
    public string[] activatePathsJaOnly;
    public string[] activatePathsEnOnly;

}

[Header("ルーム入室時に有効化するオブジェクト ルーム別")]
[SerializeField] private RoomEnterActiveSetting[] roomEnterActiveSettings;

        void Start()
        {
            if (_noticeItem != null) _noticeItem.SetActive(false);
            if (_noticeIngredients != null) _noticeIngredients.SetActive(false);
        }

        /// <summary>
        /// 初期化　
        /// ステージに含まれている部屋を登録する
        /// </summary>
        [Obsolete]
        public void Init(GameManager gameManager)
        {
            // 直下のルームを取得
            var roomChildrenList = GetComponentsInChildren<RoomManager>();

            foreach (var roomChild in roomChildrenList)
            {
                if (!_roomList.ContainsKey(roomChild.ID))
                {
                    _roomList.Add(roomChild.ID, roomChild);
                }
            }

            _saveData = gameManager.SaveManagerInstance.SaveDataInstance;

            foreach (var room in _roomList)
            {
                // ルーム初期化
                room.Value.Init();

                // 各 ObjectBase にイベント登録
                foreach (var objectData in room.Value.ObjectList)
                {
                    // 単純なフラグ代入
                    objectData.OnFlagChange += (SaveData.SaveFlag flag, int value) =>
                    {
                        _saveData.SetFlagNum(flag, value);
                        Debug.Log("StageManager OnFlagChange " + flag + " -> " + value);
                    };

                    // フラグ二段階 ＋ 自動演出１
                    objectData.OnFlagChangeAuto += (SaveData.SaveFlag flag, int value, int _stageNum,
                        SoundManager.SOUND_TYPE sound, SoundManager.SOUND_TYPE sound2) =>
                    {
                        _clickCheck = false;
                        UIStateChange();
                        SoundManager.GetInstance().Play(sound);
                        _saveData.SetFlagNum(flag, value);
                        StartCoroutine(DelayCoroutine2(flag, value, _stageNum, sound2));
                    };

                    // フラグ二段階 ＋ 自動演出２
                    objectData.OnDoubleAddFlagChange += (SaveData.SaveFlag flag, int value, int stageNum,
                        SoundManager.SOUND_TYPE sound, SoundManager.SOUND_TYPE sound2) =>
                    {
                        _clickCheck = false;
                        UIStateChange();
                        SoundManager.GetInstance().Play(sound);
                        _saveData.SetFlagNum(flag, value);
                        StartCoroutine(DelayCoroutine(flag, value, stageNum, sound2));
                    };

                    // フラグ加算
                    objectData.OnAddFlagChange += (SaveData.SaveFlag flag, int value) =>
                    {
                        _saveData.AddFlagNum(flag, value);
                    };

                    // 単発移動
                    objectData.OnEnterRoom += (int id) =>
                    {
                        EnterRoom(id);
                    };

// ★ ObjectAssetEnterRoom（拡張版）用
objectData.OnEnterRoomAsset += (ObjectAssetEnterRoom asset) =>
{
    if (asset == null) return;

    // 先に全部OFF
    //StopAllEnterRoomAnimations();
    StopAllEnterRoomObjects();

    if (asset.UseSequence && asset.RoomIDs != null && asset.RoomIDs.Length > 0)
    {
        StartCoroutine(MoveRoomsSequence(asset.RoomIDs, asset.Interval, asset.HideUI));
        return;
    }

    EnterRoom(asset.RoomID);

    // EnterRoom 後に ON
    //PlayEnterRoomAnimation(asset);
    ApplyEnterRoomObjects(asset, asset.RoomID);
};

                    // シーケンス移動
                    objectData.OnEnterRoomSequence += (IList<int> ids, float interval, bool hideUI) =>
                    {
                        StartCoroutine(MoveRoomsSequence(ids, interval, hideUI));
                    };

                    // アイテム更新
                    objectData.OnUpdateItem += (SaveData.ItemKind kind, bool value) =>
                    {
                        if (value)
                        {
                            if (_noticeItem != null)
                            {
                                _noticeItem.SetActive(true);
                                StartCoroutine(HideAfterDelay(_noticeItem, 3f));
                            }
                            _saveData.AddItemNum(kind);
                        }
                        else
                        {
                            _saveData.RemoveItemNum(kind);
                        }
                        OnUpdateItem?.Invoke();
                    };

                    // 食材更新
                    objectData.OnUpdateFood += (SaveData.FoodKind kind, bool value) =>
                    {
                        if (value)
                        {
                            if (_noticeIngredients != null)
                            {
                                _noticeIngredients.SetActive(true);
                                StartCoroutine(HideAfterDelay(_noticeIngredients, 3f));
                            }
                            _saveData.AddFoodNum(kind);
                        }
                        else
                        {
                            _saveData.RemoveFoodNum(kind);
                        }
                        OnUpdateFood?.Invoke();
                    };

                    // フラグシーケンス（途中終了でも完了扱い）
                    objectData.OnFlagSequence += (SaveData.SaveFlag flag,
                        ObjectAssetFlagSequence asset) =>
                    {
                        StartCoroutine(PlayFlagSequenceCoroutine(flag, asset));
                    };
                }
            }
        }

        /// <summary>
        /// 現在自身がいるルームを更新する
        /// </summary>
        public void UpdateNowRoom()
        {
            _roomList[_saveData.GetNowRoom()].UpdateAllObject();
        }

        /// <summary>
        /// クリックを検知して対応オブジェクトを動作させる
        /// </summary>
        public void StageClickCheck()
        {
            if (_clickCheck == false) return;

            if (UI.Dialog.DialogManager.GetInstance().IsDialogEnable())
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                const float maxDistance = 600;

                if (Physics.Raycast(ray, out hit, maxDistance))
                {
                    Debug.Log($"[Raycast] Hit object: {hit.collider.name}");
                    GameObject hitObject = hit.collider.gameObject;
                    if (hitObject == null) return;

                    // MessageTrigger を優先
                    var trigger = hitObject.GetComponent<MessageTrigger>();
                    if (trigger != null)
                    {
                        trigger.ClickAction();
                        return;
                    }

                    // 通常の ObjectBase 処理
                    var objectBase = hitObject.GetComponent<ObjectBase>();
                    if (objectBase != null &&
                        objectBase.RoomID == GetNowRoom().ID &&
                        objectBase.ClickAction())
                    {
                        _roomList[_saveData.GetNowRoom()].UpdateAllObject();
                    }

                    if (hitObject.tag != "Untagged")
                    {
                        SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                    }
                }
            }
        }

        /// <summary>
        /// ルーム入室
        /// </summary>
        [Obsolete]
        public void EnterRoom(int roomID)
        {
            var saveManager = GameManager.GetInstance().SaveManagerInstance;
    //StopAllEnterRoomAnimations(); // ★ 追加
    StopAllEnterRoomObjects();      // ★ 追加

            // タッチ無効化
            foreach (var room in _roomList)
            {
                room.Value.SettingTouch(false);
                room.Value.UpdateAllObject();
            }

            // パーティクル全 OFF
            if (_particleSystem != null)
            {
                for (int i = 0; i < _particleSystem.Length; i++)
                {
                    if (_particleSystem[i] != null)
                    {
                        _particleSystem[i].SetActive(false);
                    }
                }
            }

            // ルーム切替
            if (!_roomList.TryGetValue(roomID, out var targetRoom) || targetRoom == null)
{
    Debug.LogError($"EnterRoom failed roomID not found {roomID}");
    return;
}

targetRoom.SettingTouch(true);
targetRoom.EnterRoom();


            OnEnterRoom?.Invoke(roomID);

            // アイテム通知 OFF
            if (_noticeItem != null) _noticeItem.SetActive(false);
            if (_noticeIngredients != null) _noticeIngredients.SetActive(false);

            // ScriptableObject で演出
            ApplyRoomEnterEffect(roomID);
            // ★ 追加：通常入室（開始/上下左右）でも入室時ONを適用
ApplyEnterRoomObjectsByRoom(roomID);

        }

        /// <summary>
        /// IDからルームを取得
        /// </summary>
        public RoomManager GetRoom(int roomID)
        {
            _roomList.TryGetValue(roomID, out var result);
            return result;
        }

        /// <summary>
        /// 現在のルームを取得
        /// </summary>
        private RoomManager GetNowRoom()
        {
            _roomList.TryGetValue(_saveData.GetNowRoom(), out var result);
            return result;
        }

        [Obsolete]
        public void MoveRight()
        {
            var rightRoom = GetNowRoom()._rightRoom;
            if (rightRoom != null)
            {
                EnterRoom(rightRoom.ID);
            }
        }

        [Obsolete]
        public void MoveLeft()
        {
            var leftRoom = GetNowRoom()._leftRoom;
            if (leftRoom != null)
            {
                EnterRoom(leftRoom.ID);
            }
        }

        [Obsolete]
        public void MoveUpper()
        {
            var upperRoom = GetNowRoom().GetUpperRoom();
            if (upperRoom != null)
            {
                EnterRoom(upperRoom.ID);
            }
        }

        [Obsolete]
        public void MoveLower()
        {
            var lowerRoom = GetNowRoom()._lowerRoom;
            if (lowerRoom != null)
            {
                EnterRoom(lowerRoom.ID);
            }
        }

        [Obsolete]
public void MovePlace(int place)
{
    _saveData.SetNowRoom(place);   // ★ 追加（あなたの SaveData にある関数名に合わせて）
    EnterRoom(place);
}

        [Obsolete]
        private IEnumerator DelayCoroutine(SaveData.SaveFlag flag, int value, int stageNum,
            SoundManager.SOUND_TYPE sound)
        {
            if (stageNum == 0)
            {
                yield return new WaitForSeconds(1f);
                SoundManager.GetInstance().Play(sound);
                _saveData.SetFlagNum(flag, 2);
                _roomList[_saveData.GetNowRoom()].UpdateAllObject();
                UIStateChange();
                _clickCheck = true;
            }
            else
            {
                yield return new WaitForSeconds(1f);
                MovePlace(stageNum);
                yield return new WaitForSeconds(1f);
                _saveData.SetFlagNum(flag, 2);
                SoundManager.GetInstance().Play(sound);
                _roomList[_saveData.GetNowRoom()].UpdateAllObject();
                UIStateChange();
                _clickCheck = true;
            }
        }

        [Obsolete]
        private IEnumerator DelayCoroutine2(SaveData.SaveFlag flag, int value, int stageNum,
            SoundManager.SOUND_TYPE sound)
        {
            if (stageNum == 0)
            {
                yield return new WaitForSeconds(1f);
                _saveData.SetFlagNum(flag, 2);
                SoundManager.GetInstance().Play(sound);
                _roomList[_saveData.GetNowRoom()].UpdateAllObject();
                UIStateChange();
                _clickCheck = true;
            }
            else
            {
                yield return new WaitForSeconds(1f);
                MovePlace(stageNum);
                SoundManager.GetInstance().Play(sound);
                yield return new WaitForSeconds(1f);
                _saveData.SetFlagNum(flag, 2);
                _roomList[_saveData.GetNowRoom()].UpdateAllObject();
                UIStateChange();
                _clickCheck = true;
            }
        }

        private IEnumerator HideAfterDelay(GameObject target, float delaySeconds)
        {
            yield return new WaitForSeconds(delaySeconds);
            if (target != null) target.SetActive(false);
        }

        private void UIStateChange()
        {
            if (canvas != null)
            {
                canvas.SetActive(!canvas.activeSelf);
            }
        }

        /// <summary>
        /// ルーム入室演出を ScriptableObject から適用
        /// </summary>
        private void ApplyRoomEnterEffect(int roomID)
        {
            var saveManager = GameManager.GetInstance().SaveManagerInstance;

            if (roomEnterEffects == null) return;

            foreach (var effect in roomEnterEffects)
            {
                if (effect == null) continue;
                if (effect.roomID != roomID) continue;

                // BGM
                if (effect.changeBgm && soundManager != null)
                {
                    soundManager.BGMClipChange(effect.bgmIndex);
                }

                // パーティクル
                if (effect.useParticles && _particleSystem != null && effect.particleIndexes != null)
                {
                    foreach (var idx in effect.particleIndexes)
                    {
                        if (idx >= 0 && idx < _particleSystem.Length && _particleSystem[idx] != null)
                        {
                            _particleSystem[idx].SetActive(true);
                        }
                    }
                }

                // 一回だけ表示するメッセージ
                if (effect.useMessageOnce &&
                    effect.messageTrigger != null &&
                    effect.messageFlag != SaveData.SaveFlag.NONE)
                {
                    if (saveManager.SaveDataInstance.GetFlagNum(effect.messageFlag) == 0)
                    {
                        effect.messageTrigger.ShowMessage();
                        saveManager.SaveDataInstance.SetFlagNum(effect.messageFlag, 1);
                    }
                }

                // 同じ roomID で複数重ねたい場合は continue
                // 1個で十分なら break してもよい
            }
        }

        /// <summary>
        /// ルーム連続移動
        /// </summary>
        private IEnumerator MoveRoomsSequence(
            IList<int> ids,
            float interval,
            bool hideUI)
        {
            _clickCheck = false;

            if (hideUI && canvas != null && canvas.activeSelf)
            {
                canvas.SetActive(false);
            }

            foreach (var id in ids)
            {
                EnterRoom(id);
yield return new WaitForSecondsRealtime(Mathf.Max(0f, interval));
            }

            if (hideUI && canvas != null && !canvas.activeSelf)
            {
                canvas.SetActive(true);
            }

            _clickCheck = true;
        }

        /// <summary>
        /// フラグシーケンス実行
        /// 途中終了しても最初に「完了フラグ」を入れておく
        /// </summary>
        public IEnumerator PlayFlagSequenceCoroutine(SaveData.SaveFlag baseFlag, ObjectAssetFlagSequence asset)
{
    bool restoreCanvas = false;
    _clickCheck = false;

    if (asset.hideUIOnStart && canvas != null && canvas.activeSelf)
    {
        canvas.SetActive(false);
        restoreCanvas = true;
    }

    try
    {
        foreach (var step in asset.steps)
        {
            if (step.delay > 0f)
                yield return new WaitForSecondsRealtime(step.delay);

            if (step.changeFlag && asset.FlagKind != null)
            {
                foreach (var flag in asset.FlagKind)
                    _saveData.SetFlagNum(flag, step.flagValue);

                _roomList[_saveData.GetNowRoom()].UpdateAllObject(); // ← 各ステップで更新
            }

            if (step.playSound)
                SoundManager.GetInstance().Play(step.sound);

            if (step.moveStage)
            {
                if (_roomList.ContainsKey(step.stageNum))
                    MovePlace(step.stageNum);
            }
        }
    }
    finally
    {
        if (restoreCanvas && canvas != null) canvas.SetActive(true);
        _clickCheck = true;
    }
}

private void StopAllEnterRoomAnimations()
{
    foreach (var room in _roomList.Values)
    {
        var animators = room.GetComponentsInChildren<Animator>(true);
        foreach (var anim in animators)
        {
            anim.enabled = false;
        }
    }
}
private void PlayEnterRoomAnimation(ObjectAssetEnterRoom asset)
{
    if (asset == null) return;
    if (!asset.UseAnimation) return;
    if (asset.TargetAnimator == null) return;
    if (string.IsNullOrEmpty(asset.PlayState)) return;

    asset.TargetAnimator.enabled = true;
    asset.TargetAnimator.Play(asset.PlayState, 0, 0f);
}

private void StopAllEnterRoomObjects()
{
    foreach (var obj in _activeEnterRoomObjects)
    {
        if (obj) obj.SetActive(false);
    }
    _activeEnterRoomObjects.Clear();
}
private void ApplyEnterRoomObjects(ObjectAssetEnterRoom asset, int roomID)
{
    if (asset == null) return;
    if (!asset.UseActiveObjects) return;
    if (asset.ActivateOnEnterPaths == null) return;

    var room = GetRoom(roomID);
    if (room == null) return;

    foreach (var path in asset.ActivateOnEnterPaths)
    {
        if (string.IsNullOrEmpty(path)) continue;

        var t = room.transform.Find(path);
        if (t == null)
        {
            Debug.LogWarning($"ActivateOnEnterPaths not found roomID {roomID} path {path}");
            continue;
        }

        t.gameObject.SetActive(true);
        _activeEnterRoomObjects.Add(t.gameObject);
    }

    Debug.Log($"ApplyEnterRoomObjects roomID {roomID} count {_activeEnterRoomObjects.Count}");
}
private void ApplyEnterRoomObjectsByRoom(int roomID)
{
    StopAllEnterRoomObjects();

    var room = GetRoom(roomID);
    if (room == null) return;
    if (roomEnterActiveSettings == null) return;

    RoomEnterActiveSetting setting = null;
    for (int i = 0; i < roomEnterActiveSettings.Length; i++)
    {
        if (roomEnterActiveSettings[i] != null && roomEnterActiveSettings[i].roomID == roomID)
        {
            setting = roomEnterActiveSettings[i];
            break;
        }
    }
    if (setting == null) return;

    // いままでの設定はそのままON
    ActivatePaths(room.transform, setting.activatePaths);

    // 言語で追加分だけON
    var lang = _saveData.GetLanguage();
    if (lang == SaveData.LANGUAGE.ENGLISH)
        ActivatePaths(room.transform, setting.activatePathsEnOnly);
    else
        ActivatePaths(room.transform, setting.activatePathsJaOnly);
}

private void ActivatePaths(Transform roomRoot, string[] paths)
{
    if (paths == null) return;

    for (int i = 0; i < paths.Length; i++)
    {
        var path = (paths[i] ?? "").Trim();
        if (string.IsNullOrEmpty(path)) continue;

        var t = roomRoot.Find(path);
        if (t == null) continue;

        t.gameObject.SetActive(true);
        _activeEnterRoomObjects.Add(t.gameObject);
    }
}

public void ApplyEnterRoomObjectsByRoom_Public(int roomID)
{
    ApplyEnterRoomObjectsByRoom(roomID);
}

    }
}