using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Slider = UnityEngine.UI.Slider;
using Save;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

/// <summary>
/// 音を鳴らすクラス
/// 例
/// SoundManager.GetInstance().Play(SOUND_TYPE.Decision);
/// </summary>
public class SoundManager : MonoBehaviour
{
	[SerializeField] AudioSource[] audioSources;
    [SerializeField] AudioSource BGMSources;
    [SerializeField] AudioClip[] BGMClips;
    private int BGMCLIPNUM;

    //スライダー
    [SerializeField] private Slider _SESlider;
    [SerializeField] private Slider _BGMSlider;

	private float _SEValue;
    private float _BGMValue;

    private int _audioIndex = 0;
	private AudioClip[] _audioClips;
	private static SoundManager _main;

	public enum SOUND_TYPE
	{
		/// <summary>
		/// 決定
		/// </summary>
		Decision,
		/// <summary>
		/// ブザー
		/// </summary>
		Buzzer,
		/// <summary>
		/// 選択
		/// </summary>
		Select,
        /// <summary>
        /// 選択
        /// </summary>
        Event,
        /// <summary>
        /// 選択
        /// </summary>
        Small,
        /// <summary>
        /// 選択
        /// </summary>
        Taiko,
        /// <summary>
        /// 選択
        /// </summary>
        Shutter,
        /// <summary>
        /// 選択
        /// </summary>
        Correct,
        /// <summary>
        /// 選択
        /// </summary>
        Door,
        /// <summary>
        /// 選択
        /// </summary>
        Water,
        Water2,
        Money,
        Nuno,
        Switch,

        Num
    }
	public static SoundManager GetInstance()
	{
		return _main;
	}
	void Start()
	{
        _main = this;
		_audioClips = new AudioClip[(int)SOUND_TYPE.Num];
		for (int f = 0; f < (int)SOUND_TYPE.Num; f++)
		{
			SOUND_TYPE Type = (SOUND_TYPE)Enum.Parse(typeof(SOUND_TYPE), f.ToString());
			string typename = "Sound/" + Type.ToString();
			_audioClips[f] = (AudioClip)Resources.Load(typename);
        }

        _SESlider.value = PlayerPrefs.GetFloat("SEvalue", 0.5f);
        _BGMSlider.value = PlayerPrefs.GetFloat("BGMvalue", 0.5f);
        _SEValue = _SESlider.value;
        _BGMValue = _BGMSlider.value;
		BGMSources.volume = _BGMValue;
        
        BGMSources.clip = BGMClips[0];
        BGMSources.Play();

        //日中か夜か判別しBGMを切り替える
        /*
        SaveData saveDataInstance = GameManager.GetInstance().SaveManagerInstance.SaveDataInstance;
		int _flag = saveDataInstance.GetFlagNum(SaveData.SaveFlag.GOTO_YORU);
		if(_flag != 1)
		{
            BGMSources.clip = BGMClips[0];
            BGMCLIPNUM = 0;
        }
		else
		{
            BGMSources.clip = BGMClips[2];
            BGMCLIPNUM = 1;
        }
        BGMSources.Play();
        */
        
    }

    /// <summary>
    /// 音を鳴らす
    /// </summary>
    /// <param name="sound">音のタイプ</param>
    /// <param name="pitch">音の速度</param>
    /// <param name="volume">音の大きさ</param>
    public void Play(SOUND_TYPE sound, float pitch = 1.0f)
	{
		bool ok = false;
		try
		{
			for (int i = 0; i < _audioClips.Length; i++)
			{
				if (_audioClips[i].name == sound.ToString())
				{
					audioSources[_audioIndex].clip = _audioClips[i];

					audioSources[_audioIndex].volume = _SEValue;
					audioSources[_audioIndex].pitch = pitch;

					audioSources[_audioIndex].Play();
					_audioIndex++;
					if (_audioIndex >= audioSources.Length)
					{
						_audioIndex = 0;
					}
					ok = true;
					break;
				}
			}
		}
		catch
		{
			Debug.LogError("Sound Play Errorr!!!" + sound.ToString());
		}

		if (ok == false)
		{
			Debug.LogError("NOTSOUND!!!" + sound.ToString());
		}
	}

	/// <summary>
	/// 音を止める
	/// </summary>
	public void AllStop()
	{
		for (int i = 0; i < audioSources.Length; i++)
		{
			audioSources[i].Stop();
		}
	}

    public void SESliderOnValueChange()
    {
        // 音楽の音量をスライドバーの値に変更
        _SEValue = _SESlider.value;
        PlayerPrefs.SetFloat("SEvalue", _SEValue);
        audioSources[0].volume = _SEValue;
        audioSources[1].volume = _SEValue;
        audioSources[2].volume = _SEValue;
    }
    public void BGMSliderOnValueChange()
    {
        // 音楽の音量をスライドバーの値に変更
        //PlayerPrefs.SetFloat("BGMvalue", newBGMSliderValue);
        _BGMValue = _BGMSlider.value;
        BGMSources.volume = _BGMValue;
        PlayerPrefs.SetFloat("BGMvalue",_BGMValue);
    }

    //BGM CHANGE
    public void BGMClipChange(int i)
{
    if (BGMClips.Length <= i)
    {
        Debug.LogWarning("BGMClip index out of range.");
        return;
    }

    AudioSource audioSource = BGMSources.GetComponent<AudioSource>();
    if (audioSource == null) return;

    // すでに目的のBGMなら変更しない
    if (audioSource.clip == BGMClips[i])
    {
        return; // ← ここでスキップ
    }

    BGMSources.clip = BGMClips[i];
    BGMSources.Play();

    BGMCLIPNUM = i; // 現在のBGM番号を記録（使っていれば）
}
}
