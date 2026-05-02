using System.Collections;
using ObjectAssets;
using UnityEngine;
using UnityEngine.UIElements;

namespace ObjectAssets
{
    /// <summary>
    /// フラグを加算させるオブジェクト
    /// </summary>
    [CreateAssetMenu(fileName = "フラグダブル増減.asset", menuName = "Escape/Object/AddDoubleFlag")]
    [System.Serializable]
    public class ObjectAssetFladDoubleAdd : ObjectAssetBase
    {
		[Header("使用目的：アイテムの使用のフラグ管理_フラグ2段階")]

		[Header("使用アイテムのフラグ")]
        public Save.SaveData.SaveFlag[] FlagKind;
		[Header("フラグ加算1(/2)")]
        public int AddNum1;
		[Header("フラグ加算1後のステージNum")]
        public int StageNum;
		[Header("フラグ1→2の秒数")]
        public float AddSpan;
		[Header("フラグ加算1(1/2)のサウンド")]
        public SoundManager.SOUND_TYPE SoundKind;
		[Header("フラグ加算2(2/2)のサウンド")]
        public SoundManager.SOUND_TYPE SoundKind2;

    }
}