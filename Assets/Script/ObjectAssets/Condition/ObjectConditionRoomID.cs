using UnityEngine;
using Save;

namespace ObjectAssets.Condition
{
    /// <summary>
    /// アイテム選択の条件データ
    /// UIでアイテムを選択しているかを比較する
    /// </summary>
    [CreateAssetMenu(fileName = "ルーム選択.asset", menuName = "Escape/Condition/RoomID")]
    [System.Serializable]
    public class ObjectConditionRoomID : ObjectConditionBase
    {
        /// <summary>
        /// アイテム種類
        /// </summary>
        public int RoomID;
    }
}
