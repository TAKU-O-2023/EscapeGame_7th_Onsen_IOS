using UnityEngine;
using Save;

namespace ObjectAssets.Condition
{
    /// <summary>
    /// アイテム所持の条件データ
    /// </summary>
    [CreateAssetMenu(fileName = "フード条件.asset", menuName = "Escape/Condition/Food")]
    [System.Serializable]
    public class ObjectConditionFood : ObjectConditionBase
    {
        /// <summary>
        /// アイテム種類
        /// </summary>
        public SaveData.FoodKind FoodKind;
    }
}