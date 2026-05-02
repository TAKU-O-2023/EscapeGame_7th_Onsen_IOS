namespace Csv
{
	/// <summary>
	/// ヒントの内容を格納している
	/// </summary>
	public class HintMasterData
	{
		/// <summary>
		/// 表示文字
		/// 管理番号
		/// </summary>
		private string[] _messages;
		private string _numbers;
        /// <summary>
        /// 表示のための条件フラグ
        /// このフラグがオフなら表示をする
        /// </summary>
        public Save.SaveData.SaveFlag Flag { get; private set; }

		public HintMasterData(string[] msgs, Save.SaveData.SaveFlag flag,string nums)
		{
			_messages = msgs;
			Flag = flag;
			_numbers = nums;
		}

		public string GetMessage(int language)
		{
			return _messages[language];
		}

        public string GetNumber()
        {
            return _numbers;
        }

    }
}
