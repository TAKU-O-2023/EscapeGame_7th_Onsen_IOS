using System.Collections.Generic;
using UnityEngine;

namespace Save
{
    /// <summary>
    /// セーブデータ バイナリ化するので[System.Serializable]をつけないといけない
    /// </summary>
	[System.Serializable]
	public class SaveData
	{
		public const int MAX_FLAG = 300;
		public const int MAX_ITEM = 10;
		public const int MAX_FOOD = 8;
        /// <summary>
        /// フラグ
        /// 新規フラグを用意する場合は末尾から追加を推奨します
        /// (すでに作成したScriptableObjectの値がずれるので)
        /// </summary>
        public enum SaveFlag
        {
            NONE,
            GAMECLEAR,
            NAZO_11110_1,
            NAZO_11110_2,
            NAZO_11110_3,
            NAZO_11110_4,
            NAZO_11110_5,
            NAZO_11110_Complete,
            NAZO_12100_1,
            NAZO_12100_2,
            NAZO_12100_3,
            NAZO_12100_4,
            NAZO_12100_5,
            NAZO_12100_6,
            NAZO_12100_Complete,

            GET_WRENCH,
            USE_WRENCH,
            GET_WOODPANEL1,
            USE_WOODPANEL1,
            GET_WOODPANEL2,
            USE_WOODPANEL2,
            GET_WOODPANEL3,
            USE_WOODPANEL3,
            GET_WOODPANEL4,
            USE_WOODPANEL4,
            NAZO_13200_1,
            NAZO_13200_2,
            NAZO_13200_3,
            NAZO_13200_Complete,
            NAZO_17131_1,
            NAZO_17131_2,
            NAZO_17131_3,
            NAZO_17131_4,
            NAZO_17131_5,
            NAZO_17131_6,
            NAZO_17131_Complete,
            NAZO_1713211_1,
            NAZO_1713211_2,
            NAZO_1713211_3,
            NAZO_1713211_Complete,
            NAZO_1713311_1,
            NAZO_1713311_2,
            NAZO_1713311_3,
            NAZO_1713311_4,
            NAZO_1713311_5,
            NAZO_1713311_Complete,
            NAZO_17230_1,
            NAZO_17230_2,
            NAZO_17230_3,
            NAZO_17230_4,
            NAZO_17230_5,
            NAZO_17230_Complete,
            NAZO_23210_1,
            NAZO_23210_2,
            NAZO_23210_3,
            NAZO_23210_Complete,
            NAZO_22110_1,
            NAZO_22110_2,
            NAZO_22110_3,
            NAZO_22110_4,
            NAZO_22110_Complete,
            NAZO_21110_1,
            NAZO_21110_2,
            NAZO_21110_3,
            NAZO_21110_4,
            NAZO_21110_5,
            NAZO_21110_Complete,
            NAZO_22210_1,
            NAZO_22210_2,
            NAZO_22210_3,
            NAZO_22210_Complete,
            NAZO_22310_1,
            NAZO_22310_2,
            NAZO_22310_3,
            NAZO_22310_4,
            NAZO_22310_Complete,
            NAZO_21131_1,
            NAZO_21131_2,
            NAZO_21131_3,
            NAZO_21131_4,
            NAZO_21131_Complete,
            NAZO_212111_1,
            NAZO_212111_2,
            NAZO_212111_3,
            NAZO_212111_4,
            NAZO_212111_5,
            NAZO_212111_Complete,
            NAZO_31100_1,
            NAZO_31100_2,
            NAZO_31100_3,
            NAZO_31100_Complete,
            NAZO_32100_1,
            NAZO_32100_2,
            NAZO_32100_3,
            NAZO_32100_Complete,
            NAZO_32200_1,
            NAZO_32200_2,
            NAZO_32200_3,
            NAZO_32200_Complete,
            NAZO_32300_1,
            NAZO_32300_2,
            NAZO_32300_3,
            NAZO_32300_Complete,
            NAZO_34210_1,      
            NAZO_34210_2,
            NAZO_34210_3,
            NAZO_34210_4,
            NAZO_34210_5,
            NAZO_34210_Complete,
            NAZO_33220_1,      
            NAZO_33220_2,
            NAZO_33220_3,
            NAZO_33220_4,
            NAZO_33220_5,
            NAZO_33220_6,
            NAZO_33220_Complete,
            NAZO_34100_1,      
            NAZO_34100_2,
            NAZO_34100_3,
            NAZO_34100_Complete,
            NAZO_41100_1,      
            NAZO_41100_2,
            NAZO_41100_3,
            NAZO_41100_4,
            NAZO_41100_5,
            NAZO_41100_6,
            NAZO_41100_Complete,
            NAZO_42120_1,      
            NAZO_42120_2,
            NAZO_42120_3,
            NAZO_42120_4,
            NAZO_42120_5,
            NAZO_42120_Complete,
            NAZO_4132100_1,      
            NAZO_4132100_2,
            NAZO_4132100_3,
            NAZO_4132100_4,
            NAZO_4132100_Complete,
            NAZO_41201_1,      
            NAZO_41201_2,
            NAZO_41201_3,
            NAZO_41201_4,
            NAZO_41201_Complete,
            NAZO_12000_1,      
            NAZO_12000_2,
            NAZO_12000_3,
            NAZO_12000_Complete,
            GET_CherryBlossom,
            USE_CherryBlossom,
            GET_Towel,
            USE_Towel,
            NAZO_1713221_Complete,
            GET_TUBO,
            USE_TUBO,
            GET_HIMOKIRI,
            USE_HIMOKIRI,
            GET_SCOP,
            USE_SCOP,
            GET_PAPER,
            USE_PAPER,
            GET_HOUTYO,
            USE_HOUTYO,
            GET_KUSAKARI,
            USE_KUSAKARI,
            GET_NEKOJYARASHI,
            USE_NEKOJYARASHI,
            NAZO_21131_5,
            GET_ROCK,
            USE_ROCK,
            GET_ROCKSAUNA,
            USE_ROCKSAUNA,
            NAZO_17010_Complete,
            NAZO_17010_ItemFlag,
            NAZO_171323_1,      
            NAZO_171323_2,
            NAZO_171323_3,
            NAZO_171323_4,
            NAZO_171323_Complete,
            GET_KYABETSU,
            USE_KYABETSU,
            USE_WRENCH2,
            NAZO_23300_Complete,
            NAZO_22220_Complete,
            GET_KAMIKIRI,
            USE_KAMIKIRI,
            NAZO_33300_Complete,
            NAZO_32000_FoodGetFlag,
            NAZO_41323_Complete,
            GET_TSUKAMI,
            USE_TSUKAMI,
            GET_TARU,
            USE_TARU,
            GET_TARUWATER,
            USE_TARUWATER,
            AREA1_Complete,
            AREA2_Complete,
            AREA3_Complete,
            AREA4_Complete,
            GET_GOLDMEDAL1,
            GET_GOLDMEDAL2,
            GET_GOLDMEDAL3,
            GET_GOLDMEDAL4,
            USE_GOLDMEDAL1,
            USE_GOLDMEDAL2,
            USE_GOLDMEDAL3,
            USE_GOLDMEDAL4,
            NAZO_4132101_1,      
            NAZO_4132101_2,
            NAZO_4132101_3,
            NAZO_4132101_Complete,
            GAME_CLEAR,
            THANKS,
            MANORWOMAN,
            GET_FUDA,
            USE_FUDA,
            Item_Loose,

        }



        /// <summary>
        /// アイテムの種類
        /// フラグ同様に注意する
        /// </summary>
        public enum ItemKind
        {
            NONE,
            WRENCH,
            WOODPANEL1,
            WOODPANEL2,
            WOODPANEL3,
            WOODPANEL4,
            CherryBlossom,
            Towel,
            TUBO,
            HIMOKIRI,
            SCOP,
            PAPER,
            HOUTYO,
            KUSAKARI,
            NEKOJYARASHI,
            ROCK,
            ROCKSAUNA,
            AKARI,
            KYABETSU,
            KAMIKIRI,
            TSUKAMI,
            TARU,
            TARUWATER,
            FUDA,
        }

        /// <summary>
        /// フードの種類
        /// フラグ同様に注意する
        /// </summary>
        public enum FoodKind
        {
            /*
			FUKU,
            */
            NONE,
            GOLDMEDAL1,
            GOLDMEDAL2,
            GOLDMEDAL3,
            GOLDMEDAL4,
            KAGAMI,
        }

        /// <summary>
        /// 言語種類
        /// </summary>
        public enum LANGUAGE
		{
			JAPAN,
			ENGLISH
		}

		/// <summary>
		/// フラグ格納
		/// </summary>
		private int[] _saveFlagDataList;
		/// <summary>
		/// アイテムの所持状況
		/// </summary>
		private List<ItemKind> _itemDataList;
        /// <summary>
        /// フードの所持状況
        /// </summary>
        private List<FoodKind> _foodDataList;

        /// <summary>
        /// 今いるルームのID
        /// </summary>
        private int _nowRoom;

		/// <summary>
		/// 現在の言語
		/// </summary>
		private LANGUAGE _language;

		/// <summary>
		/// 初期化
		/// 初回起動時とセーブデータクリアで呼ぶ
		/// </summary>
		public void Init()
		{
			_saveFlagDataList = new int[MAX_FLAG];
			_itemDataList = new List<ItemKind>();
            _foodDataList = new List<FoodKind>();
            _nowRoom = 1;
		}

		public int GetFlagNum(SaveFlag flag)
		{
			return _saveFlagDataList[(int)flag];
		}

		public void SetFlagNum(SaveFlag flag, int value)
		{
            Debug.Log($"[SetFlagNum] {flag} = {value}");
			_saveFlagDataList[(int)flag] = value;
		}
		
		public void AddFlagNum(SaveFlag flag, int value)
		{
			_saveFlagDataList[(int)flag] += value;
		}

		public List<ItemKind> GetItemNum()
		{
			return _itemDataList;
		}

        public List<FoodKind> GetFoodNum()
        {
            return _foodDataList;
        }

        public void AddItemNum(ItemKind flag)
		{
			_itemDataList.Add(flag);
            //_itemNameList.Add(flag_name);
		}

        public void AddFoodNum(FoodKind flag)
        {
            _foodDataList.Add(flag);
        }


        public void RemoveItemNum(ItemKind flag)
		{
			_itemDataList.Remove(flag);
            //_itemNameList.Remove(flag_name);
        }
        public void RemoveFoodNum(FoodKind flag)
        {
            _foodDataList.Remove(flag);
        }

        public int GetNowRoom()
		{
			return _nowRoom;
		}
		public void SetNowRoom(int room)
		{
			_nowRoom = room;
		}

		public void SetLanguage(LANGUAGE language)
		{
			_language = language;
            PlayerPrefs.SetInt("Language", (int)language);
            Debug.Log((int)language);
        }

        public LANGUAGE GetLanguage()
		{
			return _language;
		}

		public void SetNowRoom(LANGUAGE language)
		{
			_language = language;
		}

        public void SaveDataCheck()
        {
            
            if(_saveFlagDataList.Length == 0)
            {
                return;
            }

            for (int i = 0; i < _saveFlagDataList.Length; i++)
            {
                // 要素が99であれば2に変更
                if (_saveFlagDataList[i] == 99)
                {
                    _saveFlagDataList[i] = 2;
                }
            }
            
        }
	}
}
