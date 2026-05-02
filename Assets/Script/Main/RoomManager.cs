using Save;
using Stage.Object;
using UnityEngine;

namespace Stage
{
	/// <summary>
	/// 部屋の管理
	/// </summary>
	public class RoomManager : MonoBehaviour
	{
		public int ID;

		/// <summary>
		/// オブジェクトの一覧
		/// StageManagerで参照するのでpublic
		/// </summary>
		public ObjectBase[] ObjectList { get; private set; } = null;

		/// <summary>
		/// 自動で動作をするオブジェクトの一覧
		/// クリックしなくても動作をする
		/// </summary>
		private AutoPlayObject[] _autoObjectList = null;

		/// <summary>
		/// ルーム進入時に動作をするオブジェクトの一覧
		/// </summary>
		private RoomEnterPlayObject[] _roomEnterObjectList = null;

		/// <summary>
		/// ルームに入った時のカメラの位置
		/// </summary>
		[SerializeField] private GameObject _cameraPosition;

		/// <summary>
		/// 左にある部屋
		/// </summary>
		[SerializeField] public RoomManager _leftRoom;

		/// <summary>
		/// 右にある部屋
		/// </summary>
		[SerializeField] public RoomManager _rightRoom;

        /// <summary>
        /// 上にある部屋
        /// </summary>
        [SerializeField] public RoomManager _upperRoom;

        /// <summary>
        /// 下にある部屋
        /// </summary>
        [SerializeField] public RoomManager _lowerRoom;

[Header("上方向のルーム制御設定")]
[SerializeField] private bool _upperRoomConditionEnabled = false;
[SerializeField] private SaveData.SaveFlag _requiredFlagForUpperRoom = SaveData.SaveFlag.NONE;
[SerializeField] private int _requiredFlagValue = 1;
private StageManager _stageManager;

        /// <summary>
        /// 部屋の初期化
        /// 部屋に含まれているオブジェクトを登録する
        /// </summary>
        public void Init()
{
    ObjectList = GetComponentsInChildren<ObjectBase>();
    _autoObjectList = GetComponentsInChildren<AutoPlayObject>();
    _roomEnterObjectList = GetComponentsInChildren<RoomEnterPlayObject>();

    _stageManager = FindObjectOfType<StageManager>();

    foreach (var objectData in ObjectList)
    {
        objectData.Init(ID);
    }
}

		/// <summary>
		/// クリック可能かを切り替える
		/// </summary>
		/// <param name="isActive"></param>
		public void SettingTouch(bool isActive)
		{
			foreach (var objectData in ObjectList)
			{
				objectData.SettingTouch(isActive);
			}
		}

        /// <summary>
        /// 入室時の処理
        /// </summary>
        /// <summary>
        /// 入室時の処理
        /// </summary>
        [System.Obsolete]
public void EnterRoom()
{
    Camera.main.transform.position = _cameraPosition.transform.position;
    Camera.main.transform.rotation = _cameraPosition.transform.rotation;

    UpdateAllObject();
    GameManager.GetInstance().SaveTemp();

    foreach (var objectData in _roomEnterObjectList)
    {
        objectData.EnterRoomToUpdate();
    }

    foreach (var trigger in GetComponentsInChildren<MessageTrigger>(true))
    {
        trigger.ForceHideMessage();
    }

    // ★最後に「入室時ON」を必ず適用
    if (_stageManager != null)
    {
        _stageManager.ApplyEnterRoomObjectsByRoom_Public(ID);
    }
}


		/// <summary>
		/// オブジェクト更新
		/// </summary>
		public void UpdateAllObject()
		{
			//自動起動オブジェクトをチェック
			foreach (var objectData in _autoObjectList)
			{
				objectData.UpdateObject();
			}

			//見た目の更新
			foreach (var objectData in ObjectList)
			{
				objectData.UpdateObject();
			}
		}

		public RoomManager GetUpperRoom()
{
    if (_upperRoomConditionEnabled && _requiredFlagForUpperRoom != SaveData.SaveFlag.NONE)
    {
        int currentValue = GameManager.GetInstance().SaveManagerInstance.SaveDataInstance.GetFlagNum(_requiredFlagForUpperRoom);
        if (currentValue >= _requiredFlagValue)
        {
            return _upperRoom;
        }
        else
        {
            return null;
        }
    }
    return _upperRoom;
}

	}
}
