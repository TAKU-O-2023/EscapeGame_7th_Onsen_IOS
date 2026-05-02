// Assets/Script/ObjectAssets/Room/RoomEnterEffect.cs

using UnityEngine;
using Save;          // ★ 追加
using Stage;        // ★ MessageTrigger の namespace に合わせて

namespace ObjectAssets
{
    [CreateAssetMenu(
        fileName = "RoomEnterEffect.asset",
        menuName = "Escape/Object/RoomEnterEffect")]
    public class RoomEnterEffect : ScriptableObject
    {
        [Header("どのルーム用か")]
        public int roomID;

        [Header("BGM")]
        public bool changeBgm = false;
        public int bgmIndex = 0;   // SoundManager.BGMClipChange の番号

        [Header("パーティクル")]
        public bool useParticles = false;
        public int[] particleIndexes; // StageManager._particleSystem のインデックス

        [Header("アニメーション")]
        public bool useAnimator1 = false;
        public string animator1StateName = "";   // 例 "WAASOBI"
        public bool useAnimator2 = false;
        public string animator2StateName = "";

        [Header("一度だけ表示するメッセージ")]
        public bool useMessageOnce = false;
        public SaveData.SaveFlag messageFlag = SaveData.SaveFlag.NONE;
        public MessageTrigger messageTrigger;
    }
}