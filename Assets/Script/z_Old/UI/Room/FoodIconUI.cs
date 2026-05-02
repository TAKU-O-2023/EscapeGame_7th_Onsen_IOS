using System;
using Save;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Room
{
    /// <summary>
    /// アイテムの表示UI
    /// </summary>
    public class FoodIconUI : MonoBehaviour
    {
        [SerializeField] private Button _foodbutton;
        [SerializeField] private GameObject _foodIcon;
        [SerializeField] private Image _foodimage;

        /// <summary>
        /// 選択パネル
        /// </summary>
        [SerializeField] private GameObject _foodselectObject;

        /// <summary>
        /// アイテムの種類
        /// </summary>
        private SaveData.FoodKind _kind = SaveData.FoodKind.NONE;

        public Action<int> OnPush;

        
        public void Init(int index)
        {
            _foodbutton.onClick.AddListener(() => { OnPush(index); });
        }
        

        private void Start()
        {
            _foodselectObject.SetActive(false);
        }

        /// <summary>
        /// アイテム表示更新
        /// アイテムの絵を変えたい場合はここにIDなどを受け取るようにして
        /// imageの更新をするとよさげ
        /// </summary>
        /// <param name="isActive"></param>
        public void SettingFoodIcon(bool isActive)
        {
            _foodIcon.gameObject.SetActive(isActive);
        }

        /// <summary>
        /// アイテム画像を切り替える
        /// </summary>
        /// <param name="kind"></param>
        public void SettingSprite(Save.SaveData.FoodKind kind)
        {
            //前と違う種類の時だけ切り替える
            if (_kind != kind)
            {
                var texture = Resources.Load(kind.ToString()) as Texture2D;
                _foodimage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            }

            _kind = kind;
        }

        /// <summary>
        /// 選択中かどうかを切り替える
        /// </summary>
        /// <param name="isActive"></param>
        
        public void SetFoodSelectActiveView(bool isActive)
        {
            _foodselectObject.gameObject.SetActive(isActive);
        }
        

        /// <summary>
        /// アイテムの種類を取得
        /// </summary>
        /// <returns></returns>
        public SaveData.FoodKind GetFood()
        {
            return _kind;
        }
    }
}
