using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.ProBuilder;

public class ScreenShot : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject[] targetImage;
    [SerializeField] private GameObject[] DisplayImage;
    [SerializeField] private GameObject[] photo;

    Camera cam;
    //GameObject canvas;
    //GameObject targetImage;
    string[] screenShotPath;
    string[] timeStamp;
    int currentScreenshotIndex = 0;

    void Awake()
    {
        cam = GameObject.Find("Main Camera").GetComponent<Camera>();

        screenShotPath = new string[3];
        timeStamp = new string[3];

        //canvas = GameObject.Find("Canvas");
        //targetImage = GameObject.Find("RawImage2");
        for (int i = 0; i < screenShotPath.Length; i++)
        {
            timeStamp[i] = ""+i;//DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff");
            screenShotPath[i] = Application.persistentDataPath + "/ScreenShot" + i + ".png";
        }
    }

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            if (!String.IsNullOrEmpty(screenShotPath[i]) && File.Exists(screenShotPath[i]))
            {
                byte[] image = File.ReadAllBytes(screenShotPath[i]);
                Texture2D tex = new Texture2D(0, 0);
                tex.LoadImage(image);
                // NGUI の UITexture に表示
                RawImage target = targetImage[i].GetComponent<RawImage>();
                target.texture = tex;
                break;
            }
        }
        
        for (int j = 0; j < 3; j++)
        {
            if (!String.IsNullOrEmpty(screenShotPath[j]) && File.Exists(screenShotPath[j]))
            {
                byte[] image = File.ReadAllBytes(screenShotPath[j]);
                Texture2D tex = new Texture2D(0, 0);
                tex.LoadImage(image);
                // NGUI の UITexture に表示
                RawImage target = DisplayImage[j].GetComponent<RawImage>();
                target.texture = tex;
            }
        }
    }

    private string GetScreenShotPath(int i)
    {
        string path = "";
        // プロジェクトファイル直下に作成
        //path = timeStamp + ".png";
        path = Application.persistentDataPath + "/ScreenShot" + i + ".png";

        // 前回のデータを削除
        File.Delete(path);

        return path;
    }
    // UIを消したい場合はcanvasを非アクティブにする
    private void UIStateChange()
    {
        canvas.SetActive(!canvas.activeSelf);
    }
    private IEnumerator CreateScreenShot(int num)
    {
        UIStateChange();
        DateTime date = DateTime.Now;
        timeStamp[num] = ""+num;//date.ToString("yyyy-MM-dd-HH-mm-ss-fff");
        // レンダリング完了まで待機
        yield return new WaitForEndOfFrame();
        RenderTexture renderTexture = new RenderTexture(Screen.width, Screen.height, 24);
        cam.targetTexture = renderTexture;
        Texture2D texture = new Texture2D(cam.targetTexture.width, cam.targetTexture.height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, cam.targetTexture.width, cam.targetTexture.height), 0, 0);
        texture.Apply();
        // 保存する画像のサイズを変えるならResizeTexture()を実行
        //		texture = ResizeTexture(texture,320,240);
        byte[] pngData = texture.EncodeToPNG();
        screenShotPath[num] = GetScreenShotPath(num);
        // ファイルとして保存するならFile.WriteAllBytes()を実行
        File.WriteAllBytes(screenShotPath[num], pngData);
        cam.targetTexture = null;
        //Displayへ表示
        DisplaySImage(num);
        ShowSSImage(num);
        Debug.Log("Done!");
        UIStateChange();
    }
    Texture2D ResizeTexture(Texture2D src, int dst_w, int dst_h)
    {
        Texture2D dst = new Texture2D(dst_w, dst_h, src.format, false);
        float inv_w = 1f / dst_w;
        float inv_h = 1f / dst_h;
        for (int y = 0; y < dst_h; ++y)
        {
            for (int x = 0; x < dst_w; ++x)
            {
                dst.SetPixel(x, y, src.GetPixelBilinear((float)x * inv_w, (float)y * inv_h));
            }
        }
        return dst;
    }
    public void ClickShootButton(int num)
    {
        SoundManager.GetInstance().Play(SoundManager.SOUND_TYPE.Shutter);
        StartCoroutine(CreateScreenShot(num));
    }
    public void ShowSSImage(int num)
    {
        for (int i = 0; i < 3; i++)
        {
            photo[i].SetActive(false);
        }

        if (!String.IsNullOrEmpty(screenShotPath[num]))
        {
            photo[num].SetActive(true);
            Debug.Log("Done1");
            byte[] image = File.ReadAllBytes(screenShotPath[num]);
            Texture2D tex = new Texture2D(0, 0);
            tex.LoadImage(image);
            // NGUI の UITexture に表示
            RawImage target = targetImage[num].GetComponent<RawImage>();
            target.texture = tex;
        }
    }

    public void DisplaySImage(int num)
    {
        if (!String.IsNullOrEmpty(screenShotPath[num]))
        {
            byte[] image = File.ReadAllBytes(screenShotPath[num]);
            Texture2D tex = new Texture2D(0, 0);
            tex.LoadImage(image);
            // NGUI の UITexture に表示
            RawImage target = DisplayImage[num].GetComponent<RawImage>();
            target.texture = tex;
        }
    }

    public void AllDelete()
    {
        for (int i = 0; i < 3; i++)
        {
            if (!String.IsNullOrEmpty(screenShotPath[i]))
            {
                File.Delete(Application.persistentDataPath + "/ScreenShot" + i + ".png");
            }
        }
    }
}