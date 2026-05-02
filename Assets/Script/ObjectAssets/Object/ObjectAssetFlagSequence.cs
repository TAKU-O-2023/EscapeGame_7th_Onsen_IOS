// Assets/Script/ObjectAssets/Flag/ObjectAssetFlagSequence.cs
using UnityEngine;
using Save;

namespace ObjectAssets
{
    [CreateAssetMenu(
        fileName = "フラグシーケンス.asset",
        menuName = "Escape/Object/FlagSequence")]
    public class ObjectAssetFlagSequence : ObjectAssetBase
    {
        [Header("対象フラグ（複数指定可）")]
        public SaveData.SaveFlag[] FlagKind;

        [Header("開始時にUIを隠すか")]
        public bool hideUIOnStart = true;

        [System.Serializable]
        public class Step
        {
            [Header("このステップに入るまで待つ秒数")]
            public float delay;

            [Header("フラグを変更するか")]
            public bool changeFlag;
            public int flagValue;   // この値にセット

            [Header("サウンドを鳴らすか")]
            public bool playSound;
            public SoundManager.SOUND_TYPE sound;

            [Header("ステージを移動するか")]
            public bool moveStage;
            public int stageNum;
        }

        [Header("実行ステップ")]
        public Step[] steps;
    }
}