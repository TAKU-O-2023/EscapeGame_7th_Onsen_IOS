using UnityEngine;
using Save;

namespace ObjectAssets.Condition
{
	/// <summary>
	/// フラグの条件データ
	/// </summary>
	[CreateAssetMenu(fileName = "ConditionFlag.asset", menuName = "Escape/Condition/Flag")]
	[System.Serializable]
	public class ObjectConditionFlag : ObjectConditionBase
	{
		[Header("使用目的：フラグの値判定条件")]
		/// <summary>
		/// フラグ種類
		/// </summary>
		[Header("対象のフラグ")]
		public SaveData.SaveFlag FlagKind;
		/// <summary>
		/// = > < 
		/// </summary>
		[Header("値の判定方法 等しい/大きい/小さい")]
		public COMPARISON Comparison;
		/// <summary>
		/// 比較する値
		/// </summary>
		[Header("フラグを判定する値")]
		public int Num;
	}
}
