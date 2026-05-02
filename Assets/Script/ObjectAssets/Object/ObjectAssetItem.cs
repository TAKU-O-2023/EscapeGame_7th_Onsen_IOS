using UnityEngine;

namespace ObjectAssets
{
	/// <summary>
	/// アイテムを取得させるオブジェクト
	/// </summary>
	[CreateAssetMenu(fileName = "アイテム.asset", menuName = "Escape/Object/Item")]
	[System.Serializable]

	public class ObjectAssetItem : ObjectAssetBase
	{
		[Header("使用目的：アイテムの入手/消去")]
		/// <summary>
		/// 手に入れるアイテムID
		/// </summary>
		[Header("入手/消去アイテムのフラグ")]
		public Save.SaveData.ItemKind ItemKind;
		/// <summary>
		/// 手に入れるか失うか
		/// </summary>
		[Header("入手/消去選択、入手にチェックつける")]
		public bool GetOrLose;
	}
}