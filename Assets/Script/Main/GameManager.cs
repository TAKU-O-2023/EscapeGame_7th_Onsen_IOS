using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ゲーム全体を管理
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// タイトルボタン
    /// </summary>
    [SerializeField] private Button _titleButton;
    /// <summary>
    /// ステージ全体管理
    /// </summary>
    public Stage.StageManager StageManagerInstance;
	/// <summary>
	/// セーブデータの管理
	/// </summary>
	public Save.SaveManager SaveManagerInstance;
	/// <summary>
	/// csv読み込み管理
	/// </summary>
	private Csv.HintMasterReader _hintMasterReaderInstance;
	/// <summary>
	/// 外部からアクセスできるようにする
	/// </summary>
	private static GameManager _main;

    public static int nowGameOverCount;
    int showAdSpan = 3;

	Save.SaveManager saveManager;

    /// <summary>
    /// ルームのUI
    /// </summary>
    [SerializeField] private UI.Room.RoomUI _roomUI = null;

    [System.Obsolete]
    void Awake()
	{
        //自信を格納し外部からアクセスできるようにする
		_main = this;
		//セーブクラス初期化
		SaveManagerInstance = new Save.SaveManager();

		//csvを読み込み
		_hintMasterReaderInstance = new Csv.HintMasterReader("HintMaster");

		//ロード
		var isFirst = SaveManagerInstance.LoadOrInitializeReturnInitialize();
		//初回何かしら処理を分けるならisFirstを参照

		//ステージ初期化
		StageManagerInstance.Init(this);
		//UIの初期化
		_roomUI.Init(StageManagerInstance, SaveManagerInstance, _hintMasterReaderInstance);

		//ルーム入室時のイベント登録
		StageManagerInstance.OnEnterRoom += (int roomID) => 
		{
			//現状のルームを設定
			SaveManagerInstance.SaveDataInstance.SetNowRoom(roomID);
		};

		//ルームでアイテムを選択した
		_roomUI.OnSelectedItem += () =>
		{
			//今いるルームを更新
			StageManagerInstance.UpdateNowRoom();
		};
		
		//ルームに入室
		StageManagerInstance.EnterRoom(SaveManagerInstance.SaveDataInstance.GetNowRoom());
	}

    void Start()
    {
		        //広告初期設定
        //Admobレス開発の時に無効化
        AdmobLibrary.FirstSetting();
        AdmobLibrary.LoadReward();
        AdmobLibrary.RequestBanner(GoogleMobileAds.Api.AdSize.Banner, GoogleMobileAds.Api.AdPosition.Top);
    	//AppOpenAdManager.Instance.LoadAd(); // 起動時に広告をロード
		//Count = PlayerPrefs.GetInt("GameCount", 0);

        //Admobレス開発の時に無効化
		/*
		if (nowGameOverCount >= showAdSpan)
		{
			Debug.Log("Interstitial");
			nowGameOverCount = 0;
			AdmobLibrary.PlayInterstitial();
			PlayerPrefs.SetInt("GameCount", nowGameOverCount);
		}
		*/
    }

    void Update()
	{
		//クリックをした時の挙動
		//何かしら演出中（フェードインアウトとか）で触らせたくないときは呼ばないようにする
		StageManagerInstance.StageClickCheck();
	}

	/// <summary>
	/// 外部からGameManagerをアクセスする際に使う
	/// </summary>
	/// <returns></returns>
	public static GameManager GetInstance()
	{
		return _main;
	}

	/// <summary>
	/// ホームキーを押したときアプリ終了時などはfalseを取得
	/// </summary>
	/// <param name="focus"></param>
	private void OnApplicationFocus(bool focus)
	{
		if(!focus)
		{
			//進行保存
			//Saveはゲームクリア時など任意のタイミングでも行う
			SaveManagerInstance.Save();
		}
		else
		{
			//Admob
	        //Admobレス開発の時に無効化
            //AppOpenAdManager.Instance.Show(); // オープン広告を表示
		}

	}

	public void HomeButton()
	{
        //進行保存
        SaveManagerInstance.Save();
		//Saveはゲームクリア時など任意のタイミングでも行う
        //Admobレス開発の時に無効化
        AdmobLibrary.DestroyBanner();
		AdmobLibrary.DestroyInterstitial();
		AdmobLibrary.DestroyReward();
        SceneManager.LoadScene("Title");
        SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
    }

	public void SaveTemp()
	{
        //進行保存
        SaveManagerInstance.Save();
    }
}
