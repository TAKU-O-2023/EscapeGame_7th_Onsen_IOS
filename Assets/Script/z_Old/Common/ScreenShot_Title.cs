using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.ProBuilder;

public class ScreenShot_Title : MonoBehaviour
{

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