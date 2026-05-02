using UnityEngine;

namespace ObjectAssets
{
    /// <summary>
    /// アイテムを取得させるオブジェクト
    /// </summary>
    [CreateAssetMenu(fileName = "フード.asset", menuName = "Escape/Object/Food")]
    [System.Serializable]

    public class ObjectAssetFood : ObjectAssetBase
    {
        /// <summary>
        /// 手に入れるアイテムID
        /// </summary>
        public Save.SaveData.FoodKind FoodKind;
        /// <summary>
        /// 手に入れるか失うか
        /// </summary>
        public bool GetOrLose;
    }
}
