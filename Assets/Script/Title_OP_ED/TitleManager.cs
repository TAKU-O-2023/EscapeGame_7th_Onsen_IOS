using System.Collections;
using System.Collections.Generic;
//using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _continueButton;
    [SerializeField] private GameObject _confirmation;
    [SerializeField] private Button _agreeButton;
    [SerializeField] private Button _disagreeButton;
    [SerializeField] private GameObject _hpGuide;

    private bool _savedata;
    private int _gameclear;


    //広告
    int showAdSpan = 3;
    public static int nowGameOverCount;

    // Start is called before the first frame update
    void Start()
    {

        //広告初期設定
        //Admobレス開発の時に無効化
        //AdmobLibrary.FirstSetting();
        //nowGameOverCount = PlayerPrefs.GetInt("GameCount", 0);
        //nowGameOverCount++;
        //PlayerPrefs.SetInt("GameCount", nowGameOverCount);
        //Debug.Log("NowGameovercount=" + nowGameOverCount);
        //GameManager関数読み出し
        var save = GameManagerDammy.GetInstance().SaveManagerInstance;
        //セーブデータ有無確認
        _savedata = save.SaveData();
        if (_savedata == true)
        {
            Debug.Log(_savedata);
        }
        else
        {
            _continueButton.interactable = false;
            Debug.Log(_savedata);
        }

        _startButton.onClick.AddListener(() =>
        {
            if(_savedata == false)
            {
                save.InitializeSaveData();
                save.Save();
                //mainシーンに遷移
                SceneManager.LoadScene("OP_New");
            }
            else
            {
                _confirmation.SetActive(true);
                _startButton.interactable = false;
                _continueButton.interactable = false;
            }
        });

        _agreeButton.onClick.AddListener(() =>
        {
            save.InitializeSaveData();
            PlayerPrefs.SetString("RememberedNum_Answer", "0");
            PlayerPrefs.SetString("RememberedNum", "0");
            PlayerPrefs.SetInt("ADphoto", 0);
            PlayerPrefs.SetInt("ADteleport", 0);
            PlayerPrefs.SetInt("StageArrive", 0);
            PlayerPrefs.SetInt("Tutorial", 0);
            PlayerPrefs.SetInt("GameClear", 0);
            PlayerPrefs.SetInt("GameClear1",0);
            PlayerPrefs.SetInt("GameClear2",0);

            save.Save();
            //mainシーンに遷移
            SceneManager.LoadScene("OP_New");
        });

        _disagreeButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Title");
        });

        _continueButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("main_backup");
        });

        //クリアしたらHP誘導
        _gameclear = PlayerPrefs.GetInt("GameClear");
        if(_gameclear == 1)
        {
            //_hpGuide.SetActive(true);
        }
        else
        {
            _hpGuide.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    //ボタンのコントロール
    //スタートボタンを押したらステージセレクトへ遷移

    //ゲームリストを押したら、AppleStoreのゲームリストへ
    public void OnClickGameListButton()
    {
#if UNITY_ANDROID
        string urlGameList = "https://play.google.com/store/apps/developer?id=TAKU_O&hl=ja&gl=JP";
#elif UNITY_IPHONE
        string urlGameList = "https://apps.apple.com/gb/developer/takuya-ohmura/id1684097818";
#endif
        //AppleStore投稿画面の起動
        Application.OpenURL(urlGameList);
    }
    //Twitterボタン押したら、Twitter画面へ
    public void OnClickTwitterButton()
    {
        //urlの作成
        //string esctext = UnityWebRequest.EscapeURL("テスト　Unity\nhttp://総務省.jp//");
        //string esctag = UnityWebRequest.EscapeURL("総務省_HP");
        //string url = "https://twitter.com/intent/tweet?text=" + esctext + "&hashtags=" + esctag;
        string url = "https://twitter.com/TAKU_O_Gamers";
        //Twitter投稿画面の起動
        Application.OpenURL(url);

        //ここに報酬の処理を記載
        //clickflag = 1;
    }
    //HPを押したら、作者HPへ
    public void OnClickHPButton()
    {
        string urlHP = "https://www.tomoshibi-games.com/gamelist/";
        //AppleStore投稿画面の起動
        Application.OpenURL(urlHP);
    }

}

