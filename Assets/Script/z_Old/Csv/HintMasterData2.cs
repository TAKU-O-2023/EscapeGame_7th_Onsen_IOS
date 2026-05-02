namespace Csv
{
	/// <summary>
	/// ヒントの内容を格納している
	/// </summary>
	public class HintMasterData2
	{
		/// <summary>
		/// 表示文字
		/// </summary>
		private string[] _messagesAnswer;
        private string _numbers;
        /// <summary>
        /// 表示のための条件フラグ
        /// このフラグがオフなら表示をする
        /// </summary>
        public Save.SaveData.SaveFlag Flag { get; private set; }

		public HintMasterData2(string[] msgs, Save.SaveData.SaveFlag flag, string nums)
		{
			_messagesAnswer = msgs;
			Flag = flag;
            _numbers = nums;
        }

        public string GetMessage(int language)
		{
			return _messagesAnswer[language];
		}

        public string GetNumber()
        {
            return _numbers;
        }

    }
}
