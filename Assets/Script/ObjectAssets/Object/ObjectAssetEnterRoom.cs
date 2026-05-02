using UnityEngine;
using Save;    // ← 追加しておくと楽
using ObjectAssets;

/// <summary>
/// 入室をさせるオブジェクト
/// </summary>
[CreateAssetMenu(
    fileName = "入室.asset",
    menuName = "Escape/Object/EnterRoom")]
[System.Serializable]
public class ObjectAssetEnterRoom : ObjectAssetBase
{
    // 単発移動
    [Header("単発移動用")]
    public int RoomID;

    // シーケンス移動
    [Header("シーケンス移動")]
    public bool UseSequence = false;
    public int[] RoomIDs;
    public float Interval = 1f;
    public bool HideUI = true;

    // ★ ここを追加（完了扱い用のフラグ）
    [Header("シーケンス完了時に立てるフラグ（任意）")]
    public bool UseCompleteFlag = false;
    public SaveData.SaveFlag CompleteFlag = SaveData.SaveFlag.NONE;
    public int CompleteValue = 1;
    
    // ★ ここが本体
    [Header("アニメーション")]
    public bool UseAnimation = false;
    public Animator TargetAnimator;
    public string PlayState;
    public bool StopOnExit = true;

    [Header("入室中だけ有効にするオブジェクト")]
public bool UseActiveObjects = false;

// 例 "Nazo_Swap/SomeEffect"
public string[] ActivateOnEnterPaths;

}