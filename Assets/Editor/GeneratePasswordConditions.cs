/*
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Save;
using ObjectAssets;
using ObjectAssets.Condition;

public class GeneratePasswordControl : EditorWindow
{
    private string code = "11111";    // 5桁のコード
    private int flagCount = 2;        // フラグ数
    private int inputCount = 4;       // 入力数（Password0〜）

    [MenuItem("Tools/Generate Password Control")]
    public static void ShowWindow()
    {
        GetWindow<GeneratePasswordControl>("Password Control Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("パスワード用 ScriptableObject 自動生成", EditorStyles.boldLabel);
        code = EditorGUILayout.TextField("5桁コード", code);
        flagCount = EditorGUILayout.IntField("フラグ数", flagCount);
        inputCount = EditorGUILayout.IntField("入力数", inputCount);

        if (GUILayout.Button("Generate Password Scripts"))
        {
            if (code.Length != 5)
            {
                EditorUtility.DisplayDialog("エラー", "5桁のコードを入力してください", "OK");
                return;
            }
            GenerateAllAssets(code, flagCount, inputCount);
        }
    }

    private void GenerateAllAssets(string code, int flagCount, int inputCount)
    {
        string basePath = $"Assets/Resources/Condition/{code}";

        for (int i = 1; i <= flagCount; i++)
        {
            string flagPath = $"{basePath}/{i}";
            if (!AssetDatabase.IsValidFolder(flagPath))
            {
                if (!AssetDatabase.IsValidFolder(basePath))
                    AssetDatabase.CreateFolder("Assets/Resources/Condition", code);
                AssetDatabase.CreateFolder(basePath, i.ToString());
            }

            string flagEnum = $"NAZO_{code}_{i}";

            // Password0〜(inputCount-1)
            for (int j = 0; j < inputCount; j++)
            {
                ObjectConditionFlag cond = ScriptableObject.CreateInstance<ObjectConditionFlag>();
                cond.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), flagEnum);
                cond.Comparison = ObjectConditionBase.COMPARISON.EQUAL;
                cond.Num = j;
                AssetDatabase.CreateAsset(cond, $"{flagPath}/PassWard{j}.asset");
            }

            // 初期化
            ObjectAssetFlagControl reset = ScriptableObject.CreateInstance<ObjectAssetFlagControl>();
            reset.FlagKind = new SaveData.SaveFlag[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), flagEnum) };
            reset.SetNum = 0;
            AssetDatabase.CreateAsset(reset, $"{flagPath}/パスワード 初期化.asset");

            // 追加
            ObjectAssetAddFlagControl add = ScriptableObject.CreateInstance<ObjectAssetAddFlagControl>();
            add.FlagKind = new SaveData.SaveFlag[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), flagEnum) };
            add.AddNum = 1;
            AssetDatabase.CreateAsset(add, $"{flagPath}/パスワード 追加.asset");

            // 10以上判定
            ObjectConditionFlag over10 = ScriptableObject.CreateInstance<ObjectConditionFlag>();
            over10.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), flagEnum);
            over10.Comparison = ObjectConditionBase.COMPARISON.UPPER;
            over10.Num = inputCount - 1;
            AssetDatabase.CreateAsset(over10, $"{flagPath}/パスワード １０以上.asset");
        }

        // Complete系フラグ（codeフォルダ直下に）
        string completeFolder = basePath;
        CreateCompleteFlag(code, "Complete", 99, completeFolder);
        CreateCompleteFlag(code, "Complete2", 2, completeFolder);
        CreateCompleteFlag(code, "Uncomplete", 0, completeFolder);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("完了", $"フラグ数{flagCount}に対して入力{inputCount}個のオブジェクトを生成しました", "OK");
    }

    private void CreateCompleteFlag(string code, string name, int value, string folderPath)
    {
        ObjectConditionFlag asset = ScriptableObject.CreateInstance<ObjectConditionFlag>();
        asset.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"NAZO_{code}_Complete");
        asset.Comparison = ObjectConditionBase.COMPARISON.EQUAL;
        asset.Num = value;
        AssetDatabase.CreateAsset(asset, $"{folderPath}/{name}.asset");
    }
}
*/