using System;
using System.Collections.Generic;
using System.Reflection;
using Csv;
//using GoogleMobileAds.Api;
//using Newtonsoft.Json.Linq;
using Save;
using Stage;
using TMPro;
using UI.Dialog;
using UI.Room;
using Unity.VisualScripting;
//using UnityEditor.VersionControl;
//using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Save.SaveData;

namespace UI.Room
{
    /// <summary>
    /// ルーム操作をするUI
    /// アイテム表示やルーム移動を行える
    /// </summary>
	public class RoomUI : MonoBehaviour
	{
        /// <summary>
        /// 画面操作ボタン
        /// </summary>
        /// 左側のルームへ行くボタン
        [SerializeField] private Button _leftButton;
		/// 右側のルームへ行くボタン
		[SerializeField] private Button _rightButton;
        /// 上側のルームへ行くボタン
        [SerializeField] private Button _upperButton;
        /// 下側のルームへ行くボタン
        [SerializeField] private Button _lowerButton;

        /// <summary>
        /// ヒント＆答えに関わるボタン
        /// </summary>
        /// ヒント　はいボタン
        [SerializeField] private Button _hintButton;
        /// 答え　はいボタン
        [SerializeField] private Button _answerButton;
        private bool _answercontrolspan;
        /// 答え　イメージ
        [SerializeField] private RawImage _answerImages;
        [SerializeField] private RawImage _answerImages2;
        [SerializeField] private List<Texture> _answeImagesList = new List<Texture>();
        private int _answerImageNum;
        private int _answerImageNum2;

        /// <summary>
        /// UIに関わるボタン
        /// </summary>
        /// UI設定ボタン
        [SerializeField] private Button _settingButton;
        /// UI写真スキップボタン
        [SerializeField] private Button _photoButtonSkip;

        /// <summary>
        /// チュートリアル
        /// </summary>
        /// チュートリアルに関連するオブジェクト
        [SerializeField] private GameObject _tutorialObject;
        /// チュートリアルの戻るボタン
        [SerializeField] private Button _tutorialButton;
        private int _tutorialFlag;
        /// <summary>
        /// 設定内ボタン
        /// </summary>
        /// 設定表示に関連するオブジェクト
        [SerializeField] private GameObject _settingObject;
        /// タイトルボタン
        [SerializeField] private Button _titleButton;
        /// 設定内のヒントボタン
        [SerializeField] private Button _hintUIButton;
        /// 設定内の音量ボタン
        [SerializeField] private Button _soundButton;
        /// 設定内の戻るボタン
        [SerializeField] private Button _returnButton;
        /// 設定内のヒント表示に関連するオブジェクト
        [SerializeField] private GameObject _hintObject;
        /// 設定内の音量表示に関連するオブジェクト
        [SerializeField] private GameObject _soundObject;

        /// <summary>
        /// 移動ボタン
        /// </summary>
        /// 移動表示に関連するオブジェクト
        [SerializeField] private GameObject _teleportObject;
        /// 移動表示に関連するオブジェクト
        [SerializeField] private GameObject[] _maskObject;
        /// 移動のボタン
        [SerializeField] private Button _teleportButton;
        /// 移動のボタン
        [SerializeField] private Button[] _teleportPlacesButton;
        /// 移動内の戻るボタン
        [SerializeField] private Button _returnTeleportButton;
        /// 移動広告内の戻るボタン
        [SerializeField] private Button _returnButton_TeleportAd;
        [SerializeField] private GameObject _teleportAdObject;
        [SerializeField] private Button _teleportAdYesButton;
        [SerializeField] private Button _teleportAdNoButton;


        /// <summary>
        /// 写真内のオブジェクト
        /// </summary>
        /// 写真ベース
        [SerializeField] private GameObject _photoObject;
        /// 写真イメージ
        [SerializeField] private RawImage _photoRawImage1;
        [SerializeField] private RawImage _photoRawImage2;
        [SerializeField] private RawImage _photoRawImage3;
        /// 写真オブジェクト
        [SerializeField] private GameObject _photoObject1;
        [SerializeField] private GameObject _photoObject2;
        [SerializeField] private GameObject _photoObject3;
        /// 写真内の戻るボタン
        [SerializeField] private Button _returnButton1;
        /// 写真内の表示ボタン
        [SerializeField] private Button _photoButton1;
        [SerializeField] private Button _photoButton2;
        [SerializeField] private Button _photoButton3;
        //　広告視聴実績
        [SerializeField] private GameObject _photoAdObject;
        public static int nowAdPlayCount;
        [SerializeField] private Button _returnButton_PhotoAd;
        [SerializeField] private Button _photoAdYesButton;
        [SerializeField] private Button _photoAdNoButton;


        /// <summary>
        /// アイテム拡大表示に関連するオブジェクト
        /// </summary>
        [SerializeField] private GameObject _itemMagnifyObject;
        /// アイテム拡大表示　閉じるボタン
        [SerializeField] private Button _itemMagnifyCloseButton;


        /// <summary>
        /// 持ち物アイコン
        /// </summary>
        /// アイテムアイコンのオリジナル
        [SerializeField] private ItemIconUI _originalItemIcon;
        /// フードアイコンのオリジナル
        [SerializeField] private FoodIconUI _originalFoodIcon;
        /// 複製したアイテムアイコンを格納
        private List<ItemIconUI> _itemIconList = new List<ItemIconUI>();
        /// 複製したフードアイコンを格納
        private List<FoodIconUI> _foodIconList = new List<FoodIconUI>();
        /// クリックしたアイテム
        private SaveData.ItemKind _selectItemKind = SaveData.ItemKind.NONE;
        /// クリックしたフード
        private SaveData.FoodKind _selectFoodKind = SaveData.FoodKind.NONE;
        /// アイテムアイコンのマックス数
        private const int MAX_ITEM_VIEW = 10;
        /// フードアイコンのマックス数
        private const int MAX_FOOD_VIEW = 4;
        /// アイテム選択時のイベント
        public Action OnSelectedItem;
        /// フード選択時のイベント
        public Action OnSelectedFood;
        //アイテム拡大表示
        private bool _setSelectStatus;
        [SerializeField] private Image _magnifyImage;
        [SerializeField] private TextMeshProUGUI _magnifyImageName;
        [SerializeField] private TextMeshProUGUI _magnifyImageName2;

        private string _magnifyItemName;
[SerializeField] private List<GameObject> jaUIObjects = new List<GameObject>();
[SerializeField] private List<GameObject> enUIObjects = new List<GameObject>();
        /// <summary>
        /// 外部からアクセスするのに使用
        /// </summary>
        public static RoomUI Instance;

        //広告
        private int _rewardValue = 0;
        public static int nowGameOverCount;

        void Start()
        {
            /*
            _tutorialFlag = PlayerPrefs.GetInt("Tutorial",0);
            if(_tutorialFlag == 0)
            {
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.CreateDialogDammy("");

                _tutorialObject.SetActive(true);
                PlayerPrefs.SetInt("Tutorial", 1);
            }
            */            
            _answercontrolspan = false;
        }


        /// <summary>
        /// 初期化
        /// </summary>
        [Obsolete]
        public void Init(Stage.StageManager stageManager, Save.SaveManager saveManager,
			Csv.HintMasterReader hintMasterReader)
		{

            //セーブデータのチェック
            saveManager.SaveDataInstance.SaveDataCheck();

            /// <summary>
            /// 広告
            /// </summary>
            /* この広告はGameManagerにあるため無効に
            //リワードの返り
            AdmobLibrary.OnReward = (double value) =>
            {
                _rewardValue += (int)value;
            };
            
            //広告初期設定
            AdmobLibrary.FirstSetting();
            AdmobLibrary.LoadReward();
            AdmobLibrary.RequestBanner(GoogleMobileAds.Api.AdSize.Banner, GoogleMobileAds.Api.AdPosition.Top);
            nowGameOverCount = PlayerPrefs.GetInt("GameCount", 0);
            nowGameOverCount++;
            PlayerPrefs.SetInt("GameCount", nowGameOverCount);
            */

            /// <summary>
            /// 画面移動
            /// </summary>
            Instance = this;
			//左の部屋へ移動
			_leftButton.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MoveLeft();
			});
			//右の部屋へ移動
			_rightButton.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MoveRight();
			});
            //上の部屋へ移動
            _upperButton.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MoveUpper();
            });
            //下の部屋へ移動
            _lowerButton.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MoveLower();
            });

            /// <summary>
            /// チュートリアル
            /// </summary>
            //戻るボタン
            _tutorialButton.onClick.AddListener(() =>
            {
                _tutorialObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });


            /// <summary>
            /// UI写真
            /// </summary>
            //UI写真ボタン
            _photoButtonSkip.onClick.AddListener(() =>
            {
                nowAdPlayCount = PlayerPrefs.GetInt("ADphoto",0);
                if(nowAdPlayCount == 0)
                {
                    var dialogManager = UI.Dialog.DialogManager.GetInstance();
                    dialogManager.CreateAdBase_Photo();
                    dialogManager.CreateDialogDammy("");
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }
                if (nowAdPlayCount == 1)
                {
                    _itemMagnifyObject.SetActive(false);
                    var dialogManager = UI.Dialog.DialogManager.GetInstance();
                    dialogManager.CreatePhoto();
                    dialogManager.CreateDialogDammy("");
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }
            });
            //写真広告Returnボタン
            _returnButton_PhotoAd.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                _photoAdObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            //写真広告Yesボタン
            _photoAdYesButton.onClick.AddListener(() =>
            {
                //Admobレス開発の時に無効化
                AdmobLibrary.ShowReward(3,"","");
                
                _photoAdObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();

                _itemMagnifyObject.SetActive(false);
                dialogManager.CreatePhoto();
                dialogManager.CreateDialogDammy("");
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });
            //写真広告Noボタン
            _photoAdNoButton.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                _photoAdObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });



            /// <summary>
            /// UI移動
            /// </summary>
            //UI移動ボタン
            _teleportButton.onClick.AddListener(() =>
            {
                nowAdPlayCount = PlayerPrefs.GetInt("ADteleport", 0);
                if (nowAdPlayCount == 0)
                {
                    var dialogManager = UI.Dialog.DialogManager.GetInstance();
                    dialogManager.CreateAdBase_Teleport();
                    dialogManager.CreateDialogDammy("");
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }
                if (nowAdPlayCount == 1)
                {
                    _itemMagnifyObject.SetActive(false);
                    var dialogManager = UI.Dialog.DialogManager.GetInstance();
                    dialogManager.CreateTeleportBase();
                    dialogManager.CreateDialogDammy("");
                    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }
            });
            //移動Returnボタン
            _returnTeleportButton.onClick.AddListener(() =>
            {
                _teleportObject.SetActive(false);

                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });
            //移動広告Returnボタン
            _returnButton_TeleportAd.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                _teleportAdObject.SetActive(false);

                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            //移動広告Yesボタン
            _teleportAdYesButton.onClick.AddListener(() =>
            {
                //AdmobLibrary.ShowReward(2,"","");

                _teleportAdObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();

                _itemMagnifyObject.SetActive(false);
                dialogManager.CreateTeleportBase();
                dialogManager.CreateDialogDammy("");
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });
            //移動広告Noボタン
            _teleportAdNoButton.onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                _teleportAdObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });

            //ボタン表示非表示
            int _stageArrive = PlayerPrefs.GetInt("StageArrive", 0);

            if(_stageArrive == 0)
            {
                for (int i = 0; i < _teleportPlacesButton.Length; i++)
                {
                    _teleportPlacesButton[i].gameObject.SetActive(false);
                }
                _teleportPlacesButton[2].gameObject.SetActive(true);
                _maskObject[0].SetActive(true);
                _maskObject[1].SetActive(true);
                _maskObject[2].SetActive(true);
                _maskObject[3].SetActive(true);
                _maskObject[4].SetActive(true);
            }
            else if (_stageArrive ==1)
            {
                for (int i = 0; i < _teleportPlacesButton.Length; i++)
                {
                    _teleportPlacesButton[i].gameObject.SetActive(true);
                }
                for (int i = 10; i < _teleportPlacesButton.Length; i++)
                {
                    _teleportPlacesButton[i].gameObject.SetActive(false);
                }
                _teleportPlacesButton[1].gameObject.SetActive(false);
                _maskObject[0].SetActive(true);
                _maskObject[1].SetActive(false);
                _maskObject[2].SetActive(true);
                _maskObject[3].SetActive(false);
                _maskObject[4].SetActive(false);

            }
            else if (_stageArrive ==2)
            {
                for (int i = 0; i < _teleportPlacesButton.Length; i++)
                {
                    _teleportPlacesButton[i].gameObject.SetActive(true);
                }
                _maskObject[0].SetActive(false);
                _maskObject[1].SetActive(false);
                _maskObject[2].SetActive(false);
                _maskObject[3].SetActive(false);
                _maskObject[4].SetActive(false);

            }
            //部屋へ移動
            _teleportPlacesButton[0].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(8);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[1].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(91);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[2].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(0);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[3].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(14);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[4].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(22);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[5].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(32);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[6].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(46);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[7].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(20);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[8].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(29);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[9].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(15);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[10].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(39);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[11].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(23);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[12].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(35);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });
            _teleportPlacesButton[13].onClick.AddListener(() =>
            {
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Select);
                stageManager.MovePlace(38);

                _teleportObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
            });


            /// <summary>
            /// UI設定
            /// </summary>
            //UI設定ボタン
            _settingButton.onClick.AddListener(() =>
            {
                _itemMagnifyObject.SetActive(false);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.CreateSetting();
                dialogManager.CreateDialogDammy("");
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                _soundObject.SetActive(false);
                _hintObject.SetActive(true);
                // 言語に応じたUIの切り替え
                SwitchLanguageUI();
                //広告をどのヒントまで見たか判別
                //ヒントを最新まで見ていれば、答えボタンをアクティブにする
                _answercontrolspan = false;
                _answerButton.interactable = false;
                var hintList1 = hintMasterReader.HintMasterDataList;
                //var hintListAnswer1 = hintMasterReader.HintMasterDataList_Answer;

                for (int i = 0; i < hintList1.Count; i++)
                {
                    var hint = hintList1[i];
                    //var hintAnswer = hintListAnswer1[i];

                    if (saveManager.SaveDataInstance.GetFlagNum(hint.Flag) == 0)
                    {
                        var num1 = hint.GetNumber();
                        var num2 = PlayerPrefs.GetString("RememberedNum");
                        if (num1 == num2)
                        {
                            _answercontrolspan = true;
                            //審査用は有効、本番は無効
                            //_answerButton.interactable = true;
                        }

                        break;
                    }
                }
            });

            //設定内ヒント表示
            _hintUIButton.onClick.AddListener(() =>
            {
                _itemMagnifyObject.SetActive(false);
                _soundObject.SetActive(false);
                _hintObject.SetActive(true);
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });
            //設定内サウンドボタン
            _soundButton.onClick.AddListener(() =>
            {
                _soundObject.SetActive(true);
                _hintObject.SetActive(false);
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });
            //設定内Returnボタン
            _returnButton.onClick.AddListener(() =>
            {
                _settingObject.SetActive(false);
                _soundObject.SetActive(false);
                _hintObject.SetActive(false);

                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });

            /// <summary>
            /// ヒント
            /// </summary>
            //ヒント内Returnボタン
            _itemMagnifyCloseButton.onClick.AddListener(() =>
            {
                var ItemIconUI = UI.Room.ItemIconUI.GetInstance();

                //背景なくす
                for (int i = 0; i < _itemIconList.Count; i++)
                {
                    _itemIconList[i].SetSelectActiveView(false);
                }
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
                _itemMagnifyObject.SetActive(false);

                ResetSelectItem();
                /*
                ItemIconUI.WakuReset();
                ItemIconUI.SetSelectActiveView(false);
                ItemIconUI.SetSelectStatus();
                SelectedButton(0);
                */

            });
            //ヒントメッセージの表示
            _hintButton.onClick.AddListener(() =>
            {
                var num_pre = PlayerPrefs.GetString("RememberedNum");

                //広告をどのヒントまで見たか判別
                //広告既視聴であれば再生しない、広告未視聴であれば再生する
                var hintList1 = hintMasterReader.HintMasterDataList;

                for (int i = 0; i < hintList1.Count; i++)
                {
                    var hint = hintList1[i];

                    if (saveManager.SaveDataInstance.GetFlagNum(hint.Flag) == 0)
                    {
                        var num1 = hint.GetNumber();
                        //PlayerPrefs.SetString("RememberedNum1", num1);

                        if (num_pre != num1)
                        {
                            //テスト用で無効、審査の時は有効に
                            //Admobレス開発の時に無効化
                            AdmobLibrary.ShowReward(0,num_pre, num1);
                            _answercontrolspan = true;
                            //アップデート対応　有効、本番は無効　テストでは、ここを有効にするとヒント見て広告でなくても答えが有効になる
                            //_answerButton.interactable = true;
                        }

                        break;
                    }
                }

                if (_rewardValue >= 0)
                {
                    //報酬を加算する
                    var hintList = hintMasterReader.HintMasterDataList;

                    for (int i = 0; i < hintList.Count; i++)
                    {
                        var hint = hintList[i];

                        if (saveManager.SaveDataInstance.GetFlagNum(hint.Flag) == 0)
                        {
                            var dialogManager = UI.Dialog.DialogManager.GetInstance();
                            //フラグがオンではないならそれを出す
                            var message = hint.GetMessage((int)saveManager.SaveDataInstance.GetLanguage());
                            var num = hint.GetNumber();
                            // PlayerPrefsに値を保存
                            //PlayerPrefs.SetString("RememberedNum", num);
                            dialogManager.CreateDialog(message);
                            //SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Decision);
                            _rewardValue = 0;
                            return;
                        }
                    }
                    //対応メッセージがないならスルーしてサウンド鳴らす
                    //SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }
            });
            //答えメッセージの表示
            _answerButton.onClick.AddListener(() =>
            {
                var num_pre = PlayerPrefs.GetString("RememberedNum_Answer");

                //広告をどのヒントまで見たか判別
                //広告既視聴であれば再生しない、広告未視聴であれば再生する
                //var hintList1 = hintMasterReader.HintMasterDataList;
                var hintListAnswer1 = hintMasterReader.HintMasterDataList_Answer;

                for (int i = 0; i < hintListAnswer1.Count; i++)
                {
                    var hintAnswer = hintListAnswer1[i];

                    if (saveManager.SaveDataInstance.GetFlagNum(hintAnswer.Flag) == 0)
                    {
                        var num1 = hintAnswer.GetNumber();
                        //PlayerPrefs.SetString("RememberedNum1_Answer", num1);

                        if (num_pre != num1)
                        {
                            //テスト用で無効、審査の時は有効に
                            //Admobレス開発の時に無効化
                            AdmobLibrary.ShowReward(1,num_pre,num1);
                        }

                        break;
                    }
                }

                if (_rewardValue >= 0)
                {
                    //報酬を加算する
                    //var hintList = hintMasterReader.HintMasterDataList;
                    var hintListAnswer = hintMasterReader.HintMasterDataList_Answer;

                    for (int i = 0; i < hintListAnswer.Count; i++)
                    {
                        //var hint = hintList[i];
                        var hintAnswer = hintListAnswer[i];

                        if (saveManager.SaveDataInstance.GetFlagNum(hintAnswer.Flag) == 0)
                        {
                            var dialogManager = UI.Dialog.DialogManager.GetInstance();
                            //フラグがオンではないならそれを出す
                            var message = hintAnswer.GetMessage((int)saveManager.SaveDataInstance.GetLanguage());
                            var num = hintAnswer.GetNumber();
                            // PlayerPrefsに値を保存
                            //PlayerPrefs.SetString("RememberedNum_Answer", num);
                            var messageAnswer = hintAnswer.GetMessage((int)saveManager.SaveDataInstance.GetLanguage());
                            dialogManager.CreateDialog(messageAnswer);
                            //画像を表示する
                            AnswerImage(num);
                            //SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Decision);
                            _rewardValue = 0;
                            return;
                        }
                    }
                    //対応メッセージがないならスルーしてサウンド鳴らす
                    //SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
                }
            });

            /// <summary>
            /// 写真内
            /// </summary>
            //写真内Returnボタン
            _returnButton1.onClick.AddListener(() =>
            {
                _photoObject.SetActive(false);
            
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.DialogClear();
                SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
            });
            _photoButton1.onClick.AddListener(() =>
            {
                _photoObject1.SetActive(true);
                _photoObject2.SetActive(false);
                _photoObject3.SetActive(false);
            });
            _photoButton2.onClick.AddListener(() =>
            {
                _photoObject1.SetActive(false);
                _photoObject2.SetActive(true);
                _photoObject3.SetActive(false);
            });
            _photoButton3.onClick.AddListener(() =>
            {
                _photoObject1.SetActive(false);
                _photoObject2.SetActive(false);
                _photoObject3.SetActive(true);
            });


            //入室時に左右移動の表示を更新
            stageManager.OnEnterRoom += (int roomID) =>
			{
				//左に移動可能なら表示
				_leftButton.gameObject.SetActive(stageManager.GetRoom(roomID)._leftRoom != null);
				//右に移動可能なら表示
				_rightButton.gameObject.SetActive(stageManager.GetRoom(roomID)._rightRoom != null);
                //上に移動可能なら表示
                _upperButton.gameObject.SetActive(stageManager.GetRoom(roomID)._upperRoom != null);
                //下に移動可能なら表示
                _lowerButton.gameObject.SetActive(stageManager.GetRoom(roomID)._lowerRoom != null);
            };

			//アイテムウィンドウを作っておく
			for (int i = 0; i < MAX_ITEM_VIEW; i++)
			{
				//アイコンUIを作成
				var itemIcon = Instantiate(_originalItemIcon).GetComponent<ItemIconUI>();
				//親オブジェクトを変更
				itemIcon.transform.parent = transform;
				var rectTransform = itemIcon.GetComponent<RectTransform>();
				//一定間隔の位置にする
                rectTransform.rotation = Quaternion.Euler(0,90,0);
				rectTransform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                rectTransform.anchoredPosition3D = new Vector3(10 + i * 118, 10, 0);
                //rectTransform.anchoredPosition = new Vector2(180 + i * 170, 0);
                //初期化処理
                itemIcon.Init(i);
				//ボタンを押したときのイベント設定
				itemIcon.OnPush += SelectedButton;
                //ボタンを押した時のイベント設定２
                //itemIcon.OnPush += SelectedItemMagnifyButton;

				itemIcon.SettingItemIcon(false);
				_itemIconList.Add(itemIcon);
			}

            //フードウィンドウを作っておく
            for (int i = 0; i < MAX_FOOD_VIEW; i++)
            {
                //アイコンUIを作成
                var foodIcon = Instantiate(_originalFoodIcon).GetComponent<FoodIconUI>();
                //親オブジェクトを変更
                foodIcon.transform.parent = transform;
                var rectTransform = foodIcon.GetComponent<RectTransform>();
                //一定間隔の位置にする
                rectTransform.rotation = Quaternion.Euler(0, 90, 0);
                rectTransform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                rectTransform.anchoredPosition3D = new Vector3(127 + i * 118, 1015, 0);
                //rectTransform.anchoredPosition = new Vector2(180 + i * 170, 0);
                //初期化処理
                foodIcon.Init(i);
                //ボタンを押したときのイベント設定
                foodIcon.OnPush += SelectedFoodButton;
                foodIcon.SettingFoodIcon(false);
                _foodIconList.Add(foodIcon);
            }


            //アイテム更新時にアイテムの表示を更新
            stageManager.OnUpdateItem += () => { UpdateItemView(saveManager); };
			UpdateItemView(saveManager);

            //アイテム更新時にアイテムの表示を更新
            stageManager.OnUpdateFood += () => { UpdateFoodView(saveManager); };
            UpdateFoodView(saveManager);

        }

        void Update()
        {
            //審査暫定処置、アンサーがtrueにならない
            //_answerButton.interactable = true;

            //リワードボタンの表示切替
            //リワードが読み込めないなら表示しない

            //審査用は無効、本番は有効
            //Admobレス開発の時に無効化
            
            _hintButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            _answerButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            _teleportAdYesButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            _teleportAdNoButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            _photoAdYesButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            _photoAdNoButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            if (_answercontrolspan == true)
            {
                _answerButton.interactable = AdmobLibrary.IsActiveReward();
                _answerButton.gameObject.SetActive(AdmobLibrary.IsActiveReward());
            }
            

            /*ここは不要
            _hintButton.interactable = AdmobLibrary.IsActiveReward();
            _teleportAdYesButton.interactable = AdmobLibrary.IsActiveReward();
            _photoAdYesButton.interactable = AdmobLibrary.IsActiveReward();
            if (_answercontrolspan == true)
            {
                _answerButton.interactable = AdmobLibrary.IsActiveReward();
            }
            */

        }

        /// <summary>
        /// アイテム表示の更新
        /// </summary>
        /// <param name="saveManager"></param>
        private void UpdateItemView(Save.SaveManager saveManager)
		{

            //一旦アイテムすべて消す
            for (int i = 0; i < MAX_ITEM_VIEW; i++)
			{
				_itemIconList[i].SettingItemIcon(false);
			}

			var items = saveManager.SaveDataInstance.GetItemNum();
            //var names = saveManager.SaveDataInstance.GetItemNameNum();
            for (int i = 0; i < items.Count; i++)
			{
				Save.SaveData.ItemKind kind = items[i];
				//所持しているものを表示
				_itemIconList[i].SettingItemIcon(true);
				_itemIconList[i].SettingSprite(kind);

                //Save.SaveData.ItemName name = names[i];
            }

            //背景なくす
            for (int i = 0; i < _itemIconList.Count; i++)
            {
                _itemIconList[i].SetSelectActiveView(false);
            }
        }


        /// <summary>
        /// アイテム表示の更新
        /// </summary>
        /// <param name="saveManager"></param>
        private void UpdateFoodView(Save.SaveManager saveManager)
        {

            //一旦アイテムすべて消す
            for (int i = 0; i < MAX_FOOD_VIEW; i++)
            {
                _foodIconList[i].SettingFoodIcon(false);
            }

            var items = saveManager.SaveDataInstance.GetFoodNum();
            for (int i = 0; i < items.Count; i++)
            {
                Save.SaveData.FoodKind kind = items[i];
                //所持しているものを表示
                _foodIconList[i].SettingFoodIcon(true);
                _foodIconList[i].SettingSprite(kind);
            }
        }

        //ボックスをクリックすると選択状態
private void SelectedButton(int index)
{
    if (_itemIconList[index] == null || !_itemIconList[index].IsVisible())
    {
        return;
    }

    _setSelectStatus = _itemIconList[index].SetSelectStatus();
    _selectItemKind = _itemIconList[index].GetItem();

    UnityEngine.Debug.Log($"[SelectedButton] index: {index}, Selected Item: {_selectItemKind}");

    if (_setSelectStatus && !_itemMagnifyObject.activeSelf && _selectItemKind != SaveData.ItemKind.NONE)
    {
        var texture = Resources.Load(_selectItemKind.ToString()) as Texture2D;
        if (texture != null)
        {
            _magnifyImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            _magnifyImageName.text = MagnifyItem();
            _magnifyImageName2.text = "";

            var dialogManager = UI.Dialog.DialogManager.GetInstance();
            dialogManager.CreateItemMagnifyBase();
            dialogManager.CreateDialogDammy("");
            _itemMagnifyObject.SetActive(true);
        }
    }

    for (int i = 0; i < _itemIconList.Count; i++)
    {
        _itemIconList[i].SetSelectActiveView(false);
    }
    _itemIconList[index].SetSelectActiveView(true);

    OnSelectedItem();
    SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Small);
}

        private void ResetSelectItem()
        {
            _selectItemKind = SaveData.ItemKind.NONE;
            OnSelectedItem();
        }

        //ボックスをクリックすると選択状態
        private void SelectedFoodButton(int index)
        {
            //背景なくす
            for (int i = 0; i < _foodIconList.Count; i++)
            {
                _foodIconList[i].SetFoodSelectActiveView(false);
            }
            //クリックしたボックスの背景出す
            //_foodIconList[index].SetFoodSelectActiveView(true);

            //選択アイテムとして取得
            _selectFoodKind = _foodIconList[index].GetFood();

            //if (!_itemMagnifyObject.activeSelf && _selectFoodKind != SaveData.FoodKind.NONE)
            if (!_itemMagnifyObject.activeSelf && _selectFoodKind != SaveData.FoodKind.NONE)
            {
                var texture = Resources.Load(_selectFoodKind.ToString()) as Texture2D;
                _magnifyImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                _magnifyImageName.text = MagnifyFood();
                _magnifyImageName2.text = MagnifyFood2();

                //拡大画面を表示する
                //_itemMagnifyObject.GetComponent<ItemIconUI>.SettingSprite(_selectItemKind);
                var dialogManager = UI.Dialog.DialogManager.GetInstance();
                dialogManager.CreateItemMagnifyBase();
                dialogManager.CreateDialogDammy("");
                _itemMagnifyObject.SetActive(true);
            }
        }

        //該当アイテムを選択しているかどうか
        public bool UseItem(Save.SaveData.ItemKind useItemKind)
		{
			return _selectItemKind == useItemKind;
		}
        //該当アイテムを選択しているかどうか
        
        public bool UseFood(Save.SaveData.FoodKind useFoodKind)
        {
            return _selectFoodKind == useFoodKind;
        }
        
public void SwitchLanguageUI()
{
    var save = GameManager.GetInstance().SaveManagerInstance;
    var language = save.SaveDataInstance.GetLanguage();

    bool isJapanese = language == SaveData.LANGUAGE.JAPAN;

    foreach (var obj in jaUIObjects)
    {
        if (obj != null) obj.SetActive(isJapanese);
    }
    foreach (var obj in enUIObjects)
    {
        if (obj != null) obj.SetActive(!isJapanese);
    }
}


        //アイテム拡大のアイテム名
        public string MagnifyItem()
        {
            var save = GameManager.GetInstance().SaveManagerInstance;
            var nowLanguage = save.SaveDataInstance.GetLanguage();

            if (nowLanguage == Save.SaveData.LANGUAGE.JAPAN)
            {
                switch (_selectItemKind.ToString())
                {
                    case "WRENCH":
                        _magnifyItemName = "レンチ＆釘抜き";
                        break;
                    case "WOODPANEL1":
                        _magnifyItemName = "木札1";
                        break;
                    case "WOODPANEL2":
                        _magnifyItemName = "木札2";
                        break;
                    case "WOODPANEL3":
                        _magnifyItemName = "木札3";
                        break;
                    case "WOODPANEL4":
                        _magnifyItemName = "木札4";
                        break;
                    case "CherryBlossom":
                        _magnifyItemName = "桜の木";
                        break;
                    case "Towel":
                        _magnifyItemName = "タオル";
                        break;
                    case "TUBO":
                        _magnifyItemName = "壺";
                        break;
                    case "HIMOKIRI":
                        _magnifyItemName = "紐切り";
                        break;
                    case "SCOP":
                        _magnifyItemName = "スコップ";
                        break;
                    case "PAPER":
                        _magnifyItemName = "何かが書かれた紙";
                        break;
                    case "HOUTYO":
                        _magnifyItemName = "包丁";
                        break;
                    case "KUSAKARI":
                        _magnifyItemName = "草刈り";
                        break;
                    case "NEKOJYARASHI":
                        _magnifyItemName = "草";
                        break;
                    case "ROCK":
                        _magnifyItemName = "岩";
                        break;
                    case "ROCKSAUNA":
                        _magnifyItemName = "熱した岩";
                        break;
                    case "AKARI":
                        _magnifyItemName = "灯り";
                        break;
                    case "KYABETSU":
                        _magnifyItemName = "キャベツ";
                        break;
                    case "KAMIKIRI":
                        _magnifyItemName = "紙切り";
                        break;
                    case "TSUKAMI":
                        _magnifyItemName = "掴み";
                        break;
                    case "TARU":
                        _magnifyItemName = "樽";
                        break;
                    case "TARUWATER":
                        _magnifyItemName = "水入り樽";
                        break;
                    case "FUDA":
                        _magnifyItemName = "札";
                        break;
                    // 他のcase文やdefault文も追加可能
                    default:
                        _magnifyItemName = "";
                        break;
                }
            }

            if (nowLanguage == Save.SaveData.LANGUAGE.ENGLISH)
            {
                switch (_selectItemKind.ToString())
                {
                    case "WRENCH":
                        _magnifyItemName = "Wrench and Nail Puller";
                        break;
                    case "WOODPANEL1":
                        _magnifyItemName = "Wooden Tag 1";
                        break;
                    case "WOODPANEL2":
                        _magnifyItemName = "Wooden Tag 2";
                        break;
                    case "WOODPANEL3":
                        _magnifyItemName = "Wooden Tag 3";
                        break;
                    case "WOODPANEL4":
                        _magnifyItemName = "Wooden Tag 4";
                        break;
                    case "CherryBlossom":
                        _magnifyItemName = "Cherry Blossom Branch";
                        break;
                    case "Towel":
                        _magnifyItemName = "Towel";
                        break;
                    case "TUBO":
                        _magnifyItemName = "Jar";
                        break;
                    case "HIMOKIRI":
                        _magnifyItemName = "String Cutter";
                        break;
                    case "SCOP":
                        _magnifyItemName = "Shovel";
                        break;
                    case "PAPER":
                        _magnifyItemName = "Paper with Writing";
                        break;
                    case "HOUTYO":
                        _magnifyItemName = "Kitchen Knife";
                        break;
                    case "KUSAKARI":
                        _magnifyItemName = "Grass Cutter";
                        break;
                    case "NEKOJYARASHI":
                        _magnifyItemName = "Grass";
                        break;
                    case "ROCK":
                        _magnifyItemName = "Rock";
                        break;
                    case "ROCKSAUNA":
                        _magnifyItemName = "Heated Rock";
                        break;
                    case "AKARI":
                        _magnifyItemName = "Light";
                        break;
                    case "KYABETSU":
                        _magnifyItemName = "Cabbage";
                        break;
                    case "KAMIKIRI":
                        _magnifyItemName = "Paper Cutter";
                        break;
                    case "TSUKAMI":
                        _magnifyItemName = "Tongs";
                        break;
                    case "TARU":
                        _magnifyItemName = "Barrel";
                        break;
                    case "TARUWATER":
                        _magnifyItemName = "Water Filled Barrel";
                        break;
                    case "FUDA":
                        _magnifyItemName = "Tag";
                        break;
                    // 他のcase文やdefault文も追加可能
                    default:
                        _magnifyItemName = "";
                        break;
                }
            }

            return _magnifyItemName;
        }

        //アイテム拡大のアイテム名
        public string MagnifyFood()
        {
            var save = GameManager.GetInstance().SaveManagerInstance;
            var nowLanguage = save.SaveDataInstance.GetLanguage();

            if (nowLanguage == Save.SaveData.LANGUAGE.JAPAN)
            {
                switch (_selectFoodKind.ToString())
                {
                    case "HON":
                        _magnifyItemName = "猿高力本(江戸)";
                        break;
                    case "TAKE":
                        _magnifyItemName = "世を繋ぐ竹";
                        break;
                    case "GOLDMEDAL1":
                        _magnifyItemName = "メダル(春)";
                        break;
                    case "GOLDMEDAL2":
                        _magnifyItemName = "メダル(夏)";
                        break;
                    case "GOLDMEDAL3":
                        _magnifyItemName = "メダル(秋)";
                        break;
                    case "GOLDMEDAL4":
                        _magnifyItemName = "メダル(冬)";
                        break;
                    // 他のcase文やdefault文も追加可能
                    default:
                        _magnifyItemName = "";
                        break;
                }
            }

            if (nowLanguage == Save.SaveData.LANGUAGE.ENGLISH)
            {
                switch (_selectFoodKind.ToString())
                {
                    case "HON":
    _magnifyItemName = "Saru Takaryoku Book (Edo)";
    break;
                    case "GOLDMEDAL1":
                        _magnifyItemName = "Medal (Spring)";
                        break;
                    case "GOLDMEDAL2":
                        _magnifyItemName = "Medal (Summer)";
                        break;
                    case "GOLDMEDAL3":
                        _magnifyItemName = "Medal (Autumn)";
                        break;
                    case "GOLDMEDAL4":
                        _magnifyItemName = "Medal (Winter)";
                        break;                    // 他のcase文やdefault文も追加可能
                    default:
                        _magnifyItemName = "";
                        break;
                }
            }

            return _magnifyItemName;
        }
public string MagnifyFood2()
        {
            var save = GameManager.GetInstance().SaveManagerInstance;
            var nowLanguage = save.SaveDataInstance.GetLanguage();
            if (nowLanguage == Save.SaveData.LANGUAGE.JAPAN)
            {
                switch (_selectFoodKind.ToString())
                    {
                        default:
                            _magnifyItemName = "";
                            break;
                    }
            }

            if (nowLanguage == Save.SaveData.LANGUAGE.ENGLISH)
                {
                    switch (_selectFoodKind.ToString())
                    {
                        default:
                            _magnifyItemName = "";
                            break;
                    }
                }

            return _magnifyItemName;
        }
        public void AnswerImage(string num)
        {
            switch (num)
            {
                case "1":
                    _answerImageNum = 0;
                    _answerImageNum2 = 1;
                    break;
                case "2":
                    _answerImageNum = 2;
                    _answerImageNum2 = 3;
                    break;
                case "3":
                    _answerImageNum = 4;
                    _answerImageNum2 = 5;
                    break;
                case "4":
                    _answerImageNum = 6;
                    _answerImageNum2 = 7;
                    break;
                case "5":
                    _answerImageNum = 8;
                    _answerImageNum2 = 9;
                    break;
                case "6":
                    _answerImageNum = 10;
                    _answerImageNum2 = 11;
                    break;
                case "7":
                    _answerImageNum = 12;
                    _answerImageNum2 = 13;
                    break;
                case "8":
                    _answerImageNum = 14;
                    _answerImageNum2 = 15;
                    break;
                case "9":
                    _answerImageNum = 16;
                    _answerImageNum2 = 17;
                    break;
                case "10":
                    _answerImageNum = 18;
                    _answerImageNum2 = 19;
                    break;
                case "11":
                    _answerImageNum = 20;
                    _answerImageNum2 = 21;
                    break;
                case "12":
                    _answerImageNum = 22;
                    _answerImageNum2 = 23;
                    break;
                case "13":
                    _answerImageNum = 24;
                    _answerImageNum2 = 25;
                    break;
                case "14":
                    _answerImageNum = 26;
                    _answerImageNum2 = 27;
                    break;
                case "15":
                    _answerImageNum = 28;
                    _answerImageNum2 = 29;
                    break;
                case "16":
                    _answerImageNum = 30;
                    _answerImageNum2 = 31;
                    break;
                case "17":
                    _answerImageNum = 32;
                    _answerImageNum2 = 33;
                    break;
                case "18":
                    _answerImageNum = 34;
                    _answerImageNum2 = 35;
                    break;
                case "19":
                    _answerImageNum = 36;
                    _answerImageNum2 = 37;
                    break;
                case "20":
                    _answerImageNum = 38;
                    _answerImageNum2 = 39;
                    break;
                case "21":
                    _answerImageNum = 40;
                    _answerImageNum2 = 41;
                    break;
                case "22":
                    _answerImageNum = 42;
                    _answerImageNum2 = 43;
                    break;
                case "23":
                    _answerImageNum = 44;
                    _answerImageNum2 = 45;
                    break;
                case "24":
                    _answerImageNum = 46;
                    _answerImageNum2 = 47;
                    break;
                case "25":
                    _answerImageNum = 48;
                    _answerImageNum2 = 49;
                    break;
                case "26":
                    _answerImageNum = 50;
                    _answerImageNum2 = 51;
                    break;
                case "27":
                    _answerImageNum = 52;
                    _answerImageNum2 = 53;
                    break;

                case "28":
                    _answerImageNum = 54;
                    _answerImageNum2 = 55;
                    break;
                case "29":
                    _answerImageNum = 56;
                    _answerImageNum2 =57;
                    break;
                case "30":
                    _answerImageNum = 58;
                    _answerImageNum2 = 59;
                    break;
                case "31":
                    _answerImageNum = 60;
                    _answerImageNum2 = 61;
                    break;
                case "32":
                    _answerImageNum = 62;
                    _answerImageNum2 = 63;
                    break;
                case "33":
                    _answerImageNum = 64;
                    _answerImageNum2 = 65;
                    break;
                case "34":
                    _answerImageNum = 66;
                    _answerImageNum2 = 67;
                    break;
                case "35":
                    _answerImageNum = 68;
                    _answerImageNum2 = 69;
                    break;
                case "36":
                    _answerImageNum = 70;
                    _answerImageNum2 = 71;
                    break;
                case "37":
                    _answerImageNum = 72;
                    _answerImageNum2 = 73;
                    break;
                case "38":
                    _answerImageNum = 74;
                    _answerImageNum2 = 75;
                    break;
                case "39":
                    _answerImageNum = 76;
                    _answerImageNum2 = 77;
                    break;
                case "40":
                    _answerImageNum = 78;
                    _answerImageNum2 = 79;
                    break;
                case "41":
                    _answerImageNum = 80;
                    _answerImageNum2 = 81;
                    break;
                case "42":
                    _answerImageNum = 82;
                    _answerImageNum2 = 83;
                    break;
                case "43":
                    _answerImageNum = 84;
                    _answerImageNum2 = 85;
                    break;
                case "44":
                    _answerImageNum = 86;
                    _answerImageNum2 = 87;
                    break;
                case "45":
                    _answerImageNum = 88;
                    _answerImageNum2 = 89;
                    break;
                case "46":
                    _answerImageNum = 90;
                    _answerImageNum2 = 91;
                    break;
                case "47":
                    _answerImageNum = 92;
                    _answerImageNum2 = 93;
                    break;
                case "48":
                    _answerImageNum = 94;
                    _answerImageNum2 = 95;
                    break;
                case "49":
                    _answerImageNum = 96;
                    _answerImageNum2 = 97;
                    break;
                case "50":
                    _answerImageNum = 98;
                    _answerImageNum2 = 99;
                    break;
                case "51":
                    _answerImageNum = 100;
                    _answerImageNum2 = 101;
                    break;
                case "52":
                    _answerImageNum = 102;
                    _answerImageNum2 = 103;
                    break;
                case "53":
                    _answerImageNum = 104;
                    _answerImageNum2 = 105;
                    break;
                case "54":
                    _answerImageNum = 106;
                    _answerImageNum2 = 107;
                    break;
                case "55":
                    _answerImageNum = 108;
                    _answerImageNum2 = 109;
                    break;
                case "56":
                    _answerImageNum = 110;
                    _answerImageNum2 = 111;
                    break;
                case "57":
                    _answerImageNum = 112;
                    _answerImageNum2 = 113;
                    break;
                case "58":
                    _answerImageNum = 114;
                    _answerImageNum2 = 115;
                    break;
                case "59":
                    _answerImageNum = 116;
                    _answerImageNum2 = 117;
                    break;
                case "60":
                    _answerImageNum = 118;
                    _answerImageNum2 = 119;
                    break;
                case "61":
                    _answerImageNum = 120;
                    _answerImageNum2 = 121;
                    break;
                case "62":
                    _answerImageNum = 122;
                    _answerImageNum2 = 123;
                    break;
                case "63":
                    _answerImageNum = 124;
                    _answerImageNum2 = 125;
                    break;
                case "64":
                    _answerImageNum = 126;
                    _answerImageNum2 = 127;
                    break;
                case "65":
                    _answerImageNum = 128;
                    _answerImageNum2 = 129;
                    break;
                case "67":
                    _answerImageNum = 130;
                    _answerImageNum2 = 131;
                    break;
                case "68":
                    _answerImageNum = 132;
                    _answerImageNum2 = 133;
                    break;
                case "69":
                    _answerImageNum = 134;
                    _answerImageNum2 = 135;
                    break;
                case "70":
                    _answerImageNum = 136;
                    _answerImageNum2 = 137;
                    break;
                case "71":
                    _answerImageNum = 138;
                    _answerImageNum2 = 139;
                    break;
                case "72":
                    _answerImageNum = 140;
                    _answerImageNum2 = 141;
                    break;
                case "73":
                    _answerImageNum = 142;
                    _answerImageNum2 = 999;
                    break;
                case "66":
                    _answerImageNum = 142;
                    _answerImageNum2 = 999;
                    break;

                default:
                    _answerImageNum = 999;
                    _answerImageNum2 = 999;
                    break;
            }

            if(_answerImageNum != 999)
            {
                _answerImages.gameObject.SetActive(true);
                _answerImages.texture = _answeImagesList[_answerImageNum];
            }
            if (_answerImageNum2 != 999)
            {
                _answerImages2.gameObject.SetActive(true);
                _answerImages2.texture = _answeImagesList[_answerImageNum2];
            }
        }
    }
}
