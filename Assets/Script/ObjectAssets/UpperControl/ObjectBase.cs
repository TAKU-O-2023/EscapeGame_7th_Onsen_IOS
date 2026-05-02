using ObjectAssets;
using ObjectAssets.Condition;
using UnityEngine;
using Save;
using System;
using UI.Room;
using System.Collections;
using System.Collections.Generic;

namespace Stage.Object
{
    /// <summary>
    /// ルーム内に配置されるオブジェクト一個単位の処理
    /// 明かりをつけるスイッチのフラグ操作や
    /// 落ちてるアイテムの取得など
    /// </summary>
    public class ObjectBase : MonoBehaviour
    {
        private StageManager stageManager;

        [Multiline(5)]
        [SerializeField] private string _comment;

        [SerializeField] ObjectConditionBase[] _clickConsitionList;

        [SerializeField] ObjectAssetBase[] _objectDataList;

        public Action<SaveData.SaveFlag, int> OnFlagChange;
        public Action<SaveData.SaveFlag, int, int, SoundManager.SOUND_TYPE, SoundManager.SOUND_TYPE> OnFlagChangeAuto;
        public Action<SaveData.SaveFlag, int> OnAddFlagChange;
        public Action<SaveData.SaveFlag, int, int, SoundManager.SOUND_TYPE, SoundManager.SOUND_TYPE> OnDoubleAddFlagChange;
        public Action<SaveData.SaveFlag, int> OnClearFlagControl;
        public Action<SaveData.SaveFlag, int> OnDoubleFlagControl;

        public Action<int> OnEnterRoom;
        public Action<IList<int>, float, bool> OnEnterRoomSequence;

        public Action<SaveData.ItemKind, bool> OnUpdateItem;
        public Action<SaveData.FoodKind, bool> OnUpdateFood;

        private SaveData _saveDataInstance;

        private Transform[] _viewObjects;

        public int RoomID { get; private set; } = 0;

        private BoxCollider _boxCollider;

        public Action<SaveData.SaveFlag, ObjectAssetFlagSequence> OnFlagSequence;
public Action<ObjectAssetEnterRoom> OnEnterRoomAsset;
private List<GameObject> _activeEnterRoomObjects = new List<GameObject>();

        //----------------------------------------------------------
        // 追加: StageManager の取得
        //----------------------------------------------------------
        private void Awake()
        {
            stageManager = FindObjectOfType<StageManager>();
            if (stageManager == null)
            {
                Debug.LogError("StageManager がシーンに存在しません。");
            }
        }

        /// <summary>
        /// 初期化
        /// </summary>
        public void Init(int roomID)
        {
            RoomID = roomID;
            _saveDataInstance = GameManager.GetInstance().SaveManagerInstance.SaveDataInstance;
            _viewObjects = transform.GetComponentsInChildren<Transform>();
            _boxCollider = GetComponent<BoxCollider>();
        }

        public virtual void UpdateObject()
        {
            bool view = IsCondition(_clickConsitionList);
            foreach (var objectData in _viewObjects)
            {
                objectData.gameObject.SetActive(view);
            }
        }

        public virtual void EnterRoomToUpdate()
        {

        }

        /// <summary>
        /// クリック時の挙動
        /// </summary>
        public bool ClickAction()
        {
            if (IsCondition(_clickConsitionList))
            {
                PlayAction();
                return true;
            }
            return false;
        }

        public void SettingTouch(bool isActive)
        {
            if (_boxCollider != null)
            {
                _boxCollider.enabled = isActive;
            }
        }

        /// <summary>
        /// 登録された ObjectAsset を実行
        /// </summary>
        protected void PlayAction()
        {
            foreach (var objectData in _objectDataList)
            {
                //------------------------------------------------------
                // フラグ設定
                //------------------------------------------------------
                if (objectData is ObjectAssetFlagControl flagData)
                {
                    foreach (var flag in flagData.FlagKind)
                    {
                        OnFlagChange?.Invoke(flag, flagData.SetNum);
                    }
                }

                //------------------------------------------------------
                // フラグ二段階（Auto）
                //------------------------------------------------------
                else if (objectData is ObjectAssetClearFlagControl clearData)
                {
                    foreach (var flag in clearData.FlagKind)
                    {
                        OnFlagChangeAuto?.Invoke(flag,
                            clearData.SetNum,
                            clearData.StageNum,
                            clearData.SoundKind,
                            clearData.SoundKind2);
                    }
                }

                //------------------------------------------------------
                // フラグ加算
                //------------------------------------------------------
                else if (objectData is ObjectAssetAddFlagControl addData)
                {
                    foreach (var flag in addData.FlagKind)
                    {
                        OnAddFlagChange?.Invoke(flag, addData.AddNum);
                    }
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }

                //------------------------------------------------------
                // フラグ二段階（Double）
                //------------------------------------------------------
                else if (objectData is ObjectAssetFladDoubleAdd dblData)
                {
                    foreach (var flag in dblData.FlagKind)
                    {
                        OnDoubleAddFlagChange?.Invoke(flag,
                            dblData.AddNum1,
                            dblData.StageNum,
                            dblData.SoundKind,
                            dblData.SoundKind2);
                    }
                }

                //------------------------------------------------------
                // 部屋移動（通常 or シーケンス）
                //------------------------------------------------------
                else if (objectData is ObjectAssetEnterRoom enterRoomData)
{
    if (OnEnterRoomAsset != null)
    {
        OnEnterRoomAsset.Invoke(enterRoomData);
        return;
    }

    // 旧方式
    if (enterRoomData.UseSequence && enterRoomData.RoomIDs != null && enterRoomData.RoomIDs.Length > 0)
    {
        OnEnterRoomSequence?.Invoke(enterRoomData.RoomIDs, enterRoomData.Interval, enterRoomData.HideUI);
    }
    else
    {
        OnEnterRoom?.Invoke(enterRoomData.RoomID);
    }
}

                //------------------------------------------------------
                // アイテム
                //------------------------------------------------------
                else if (objectData is ObjectAssetItem itemData)
                {
                    OnUpdateItem?.Invoke(itemData.ItemKind, itemData.GetOrLose);
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Taiko);
                }

                //------------------------------------------------------
                // 食材
                //------------------------------------------------------
                else if (objectData is ObjectAssetFood foodData)
                {
                    OnUpdateFood?.Invoke(foodData.FoodKind, foodData.GetOrLose);
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Taiko);
                }

                //------------------------------------------------------
                // フラグシーケンス（途中終了しても完了扱い）
                //------------------------------------------------------
                else if (objectData is ObjectAssetFlagSequence seq)
                {
                    if (stageManager != null)
                    {
                        StartCoroutine(stageManager.PlayFlagSequenceCoroutine(
                            SaveData.SaveFlag.NONE, seq));
                    }
                    else
                    {
                        Debug.LogError("StageManager が見つからないため FlagSequence が実行できません");
                    }
                }

            }
        }

        //----------------------------------------------------------
        // 条件チェック
        //----------------------------------------------------------
        protected bool IsCondition(ObjectConditionBase[] conditionList)
        {
            foreach (var conditionData in conditionList)
            {
                bool isOk = false;

                // フラグ条件
                if (conditionData is ObjectConditionFlag conditionFlag)
                {
                    int flagNum = _saveDataInstance.GetFlagNum(conditionFlag.FlagKind);
                    switch (conditionFlag.Comparison)
                    {
                        case ObjectConditionBase.COMPARISON.EQUAL:
                            isOk = flagNum == conditionFlag.Num;
                            break;
                        case ObjectConditionBase.COMPARISON.UNDER:
                            isOk = flagNum < conditionFlag.Num;
                            break;
                        case ObjectConditionBase.COMPARISON.UPPER:
                            isOk = flagNum > conditionFlag.Num;
                            break;
                    }
                }

                // アイテム条件
                else if (conditionData is ObjectConditionItem conditionItem)
                {
                    isOk = _saveDataInstance
                        .GetItemNum()
                        .Exists(x => x == conditionItem.ItemKind);
                }

                // 選択アイテム
                else if (conditionData is ObjectConditionItemSelect conditionItemSelect)
                {
                    isOk = RoomUI.Instance.UseItem(conditionItemSelect.ItemKind);
                }

                // ルームID条件
                else if (conditionData is ObjectConditionRoomID conditionRoomID)
                {
                    int now = _saveDataInstance.GetNowRoom();
                    isOk = (now == conditionRoomID.RoomID);
                }

                if (!isOk)
                {
                    return false;
                }
            }
            return true;
        }
    }
}