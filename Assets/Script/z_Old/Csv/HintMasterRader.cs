using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Csv
{
	/// <summary>
	/// ヒントのcsvを読み込む
	/// </summary>
	public class HintMasterReader
	{
		private string _fileName = "";

		public List<HintMasterData> HintMasterDataList { get; private set; } = new List<HintMasterData>();
        public List<HintMasterData2> HintMasterDataList_Answer { get; private set; } = new List<HintMasterData2>();

        private enum CSVParserState
		{
			BEGIN_FIELD,
			PLAIN,
			QUOTE,
			END_FIELD,
		};

		public HintMasterReader(string fileName)
		{
			_fileName = fileName;
			ReadData();
		}

		/// <summary>
		/// csvデータ読み込み
		/// </summary>
		private void ReadData()
		{
			TextAsset textCsvAsset;
            TextAsset textCsvAsset_Answer;
            textCsvAsset = Resources.Load(string.Format("Master/{0}", "HintMaster")) as TextAsset;
            textCsvAsset_Answer = Resources.Load(string.Format("Master/{0}", "HintMaster_Answer")) as TextAsset;
            //textCsvAsset = Resources.Load(string.Format("Master/{0}", _fileName)) as TextAsset;
            var csv = ConvertCSV(textCsvAsset.ToString());
            foreach (var columns in csv)
			{
				string[] csvArr = columns;

				//データを設定する
				int index = 0;
				//文言
				string[] msgs = csvArr[index].Split('|');
				index++;
				//フラグ
				Save.SaveData.SaveFlag flag = (Save.SaveData.SaveFlag)Enum.Parse(typeof(Save.SaveData.SaveFlag), csvArr[index]);
				index++;
				//管理番号
				string nums = csvArr[index];

                //ヒントデータ格納
                HintMasterDataList.Add(new HintMasterData(msgs, flag, nums));
			}
            var csv_answer = ConvertCSV(textCsvAsset_Answer.ToString());
            foreach (var columns in csv_answer)
            {
                string[] csvArr = columns;

                //データを設定する
                int index = 0;
                //文言
                string[] msgs = csvArr[index].Split('|');
                index++;
                //フラグ
                Save.SaveData.SaveFlag flag = (Save.SaveData.SaveFlag)Enum.Parse(typeof(Save.SaveData.SaveFlag), csvArr[index]);
                index++;
                //管理番号
                string nums = csvArr[index];

                //ヒントデータ格納
                HintMasterDataList_Answer.Add(new HintMasterData2(msgs, flag, nums));
            }
            textCsvAsset = null;
            textCsvAsset_Answer = null;
        }

        /// <summary>
        /// csvを文字列に変換
        /// </summary>
        /// <param name="csvText"></param>
        /// <returns></returns>
        private List<string[]> ConvertCSV(string csvText)
		{
			StringReader reader = new StringReader(csvText);
			List<string[]> csvDatas = new List<string[]>();
			bool isTop = false;
			// reader.Peaekが-1になるまで
			while (reader.Peek() != -1)
			{
				// 一行ずつ読み込み
				string line = reader.ReadLine();
				//先頭は飛ばす
				if (!isTop)
				{
					isTop = true;
					continue;
				} 
				// , 区切りでリストに追加
				csvDatas.Add(line.Split(',')); 
			}
			return csvDatas;
		}
	}
}

