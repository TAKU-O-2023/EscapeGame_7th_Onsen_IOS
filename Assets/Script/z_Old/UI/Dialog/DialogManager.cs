using UnityEngine;
using System.Collections.Generic;


namespace UI.Dialog
{
	/// <summary>
	/// ダイアログの管理します
	/// </summary>
	public class DialogManager : MonoBehaviour
	{
		private static DialogManager Instance;
		public List<DialogBase> DialogList { get; private set; }
		[SerializeField] private DialogBase OriginalDialogBase;
        [SerializeField] private DialogBase OriginalDialogBase2;
        [SerializeField] private GameObject OriginalSettingBase;
        [SerializeField] private GameObject OriginalPhotoBase;
        [SerializeField] private GameObject OriginalItemMagnifyBase;
        [SerializeField] private GameObject OriginalAddPhotoBase;
        [SerializeField] private GameObject OriginalTeleportBase;
        [SerializeField] private GameObject OriginalAddTleportBase;
        [SerializeField] private GameObject OriginalTutorialBase;


        void Awake()
		{
			Instance = this;
			DialogList = new List<DialogBase>();
		}

		public static DialogManager GetInstance()
		{
			return Instance;
		}

        /// <summary>
        /// ダイアログを生み出す
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public void CreateSetting()
		{
			OriginalSettingBase.SetActive(true);
        }
        public void CreatePhoto()
        {
            OriginalPhotoBase.SetActive(true);
        }
        public void CreateItemMagnifyBase()
        {
            OriginalItemMagnifyBase.SetActive(true);
        }
        public void CreateAdBase_Photo()
        {
            OriginalAddPhotoBase.SetActive(true);
        }
        public void CreateTeleportBase()
        {
            OriginalTeleportBase.SetActive(true);
        }
        public void CreateAdBase_Teleport()
        {
            OriginalAddTleportBase.SetActive(true);
        }
        public void CreateTutorialBase()
        {
            OriginalTutorialBase.SetActive(true);
        }


        /// <summary>
        /// ダイアログを生み出す
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public DialogBase CreateDialog(string text)
		{
			DialogBase dialog = Instantiate(OriginalDialogBase);
			dialog.DialogSetting(text);
            //dialog.DialogSettingAnswer(textAnswer);
			dialog.transform.SetParent(this.transform);
			dialog.transform.transform.localPosition = new Vector3(0, 0, 0);
			dialog.transform.transform.localScale = new Vector3(1, 1, 1);
			dialog.gameObject.SetActive(true);

			DialogList.Add(dialog);

			dialog.OnClose += () =>
			{
				DialogList.Remove(dialog);
			};
			return dialog;
		}

		public DialogBase CreateDialogDammy(string text)
		{
            DialogBase dialog = Instantiate(OriginalDialogBase2);
            //dialog.DialogSetting("");
            dialog.transform.SetParent(this.transform);
            DialogList.Add(dialog);

            dialog.OnClose += () =>
            {
                DialogList.Remove(dialog);
            };
            return dialog;

        }

        /// <summary>
        /// すべてのダイアログを消す
        /// </summary>
        public void DialogClear()
		{
			for (int i = 0; i < DialogList.Count; i++)
			{
				DialogList[i].Close();
				//DialogList[i] = null;
			}
			DialogList.Clear();
		}

		/// <summary>
		/// ダイアログが一個以上存在しているか
		/// </summary>
		/// <returns></returns>
		public bool IsDialogEnable()
		{
			return DialogList.Count >= 1;
		}
	}
}