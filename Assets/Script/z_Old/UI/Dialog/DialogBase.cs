using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UI.Dialog
{
	/// <summary>
	/// ダイアログ一個単位の挙動
	/// </summary>
	public class DialogBase : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _dialogText;
        [SerializeField] private TextMeshProUGUI _dialogTextAnswer;
        [SerializeField] private Button _oneSelectButton;
        [SerializeField] private RawImage _answerImage;
        [SerializeField] private RawImage _answerImage2;

        /// <summary>
        /// ヒント答えのオブジェクト
        /// </summary>
        [SerializeField] private GameObject _hintAnswerMessage;
        [SerializeField] private GameObject _hintAnswerDiagram;

        public Action OnClose;

        void Start()
        {
        }

        /// <summary>
        /// ダイアログの設定
        /// 表示テキストの設定などを行う
        /// </summary>
        /// <param name="text"></param>
        public void DialogSetting(string text)
		{
			_dialogText.text = text;
			_oneSelectButton.onClick.AddListener(() =>
			{
                _answerImage.gameObject.SetActive(false);
                _answerImage2.gameObject.SetActive(false);
                Close();
			});
		}

        public void DialogSettingAnswer(string text)
        {
            _dialogTextAnswer.text = text;
            _oneSelectButton.onClick.AddListener(() =>
            {
                Close();
            });
        }

        /// <summary>
        /// 消したときの処理
        /// </summary>
        public void Close()
		{
			OnClose?.Invoke();
			Destroy(gameObject);
		}
	}
}
