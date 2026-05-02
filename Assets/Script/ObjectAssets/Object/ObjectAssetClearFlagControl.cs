using UnityEngine;

namespace ObjectAssets
{
	/// <summary>
	/// フラグを代入するオブジェクト
	/// </summary>
	[CreateAssetMenu(fileName = "フラグ.asset", menuName = "Escape/Object/ClearFlag")]
	[System.Serializable]
	public class ObjectAssetClearFlagControl : ObjectAssetBase
	{
		public Save.SaveData.SaveFlag[] FlagKind;
		public int SetNum;
		public int StageNum;
		public SoundManager.SOUND_TYPE SoundKind;
        public SoundManager.SOUND_TYPE SoundKind2;
    }
}
