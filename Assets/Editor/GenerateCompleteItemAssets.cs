using UnityEngine;
using UnityEditor;
using System.IO;
using Save;
using ObjectAssets;
using ObjectAssets.Condition;

public class GenerateCompleteItemAssets : EditorWindow
{
    [MenuItem("Tools/Generate CompleteItem Assets")]
    public static void ShowWindow()
    {
        GetWindow<GenerateCompleteItemAssets>("CompleteItem Generator");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Generate CompleteItem Assets"))
        {
            GenerateAssets();
            EditorUtility.DisplayDialog("完了", "CompleteItem関連のアセットを生成しました", "OK");
        }
    }

    private void GenerateAssets()
    {
        Sprite[] items = Resources.LoadAll<Sprite>("CompleteItem");
        foreach (var item in items)
        {
            string itemName = item.name.Split('_')[0];

            // Condition フォルダ作成
            string conditionPath = $"Assets/Resources/Condition/CompleteItem/{itemName}";
            if (!Directory.Exists(conditionPath)) Directory.CreateDirectory(conditionPath);

            // ObjectData フォルダ作成
            string objectDataPath = $"Assets/Resources/ObjectData/CompleteItem";
            if (!Directory.Exists(objectDataPath)) Directory.CreateDirectory(objectDataPath);

            // GET_フラグ = 0
            CreateConditionFlag(conditionPath, itemName, $"{itemName}", 0);

            // GET_フラグ = 1
            CreateConditionFlag(conditionPath, itemName, $"{itemName}_GET", 1);

            // USE_フラグ = 0
            CreateConditionFlag(conditionPath, itemName, $"{itemName}_NOUSE", 0, isUse: true);

            // USE_フラグ = 99
            CreateConditionFlag(conditionPath, itemName, $"{itemName}_USE", 99, isUse: true);

            // USE_フラグ = 2
            CreateConditionFlag(conditionPath, itemName, $"{itemName}_USE2", 2, isUse: true);

            // GET フラグ設定アセット
            ObjectAssetFlagControl getFlag = ScriptableObject.CreateInstance<ObjectAssetFlagControl>();
            getFlag.FlagKind = new[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"GET_{itemName}") };
            getFlag.SetNum = 1;
            AssetDatabase.CreateAsset(getFlag, $"{objectDataPath}/{itemName}_GET.asset");

            // Food GET アセット
            ObjectAssetFood foodGet = ScriptableObject.CreateInstance<ObjectAssetFood>();
            foodGet.FoodKind = (SaveData.FoodKind)System.Enum.Parse(typeof(SaveData.FoodKind), itemName);
            foodGet.GetOrLose = true;
            AssetDatabase.CreateAsset(foodGet, $"{objectDataPath}/{itemName}_GETLIST.asset");

            // USE_DOUBLE アセット
            ObjectAssetFladDoubleAdd useDouble = ScriptableObject.CreateInstance<ObjectAssetFladDoubleAdd>();
            useDouble.FlagKind = new[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"USE_{itemName}") };
            useDouble.AddNum1 = 99;
            useDouble.StageNum = 0;
            useDouble.AddSpan = 3;
            useDouble.SoundKind = SoundManager.SOUND_TYPE.Taiko;
            useDouble.SoundKind2 = SoundManager.SOUND_TYPE.Correct;
            AssetDatabase.CreateAsset(useDouble, $"{objectDataPath}/{itemName}_USE_DOUBLE.asset");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void CreateConditionFlag(string path, string itemName, string assetName, int value, bool isUse = false)
    {
        ObjectConditionFlag cond = ScriptableObject.CreateInstance<ObjectConditionFlag>();
        string prefix = isUse ? "USE" : "GET";
        cond.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"{prefix}_{itemName}");
        cond.Comparison = ObjectConditionBase.COMPARISON.EQUAL;
        cond.Num = value;
        AssetDatabase.CreateAsset(cond, $"{path}/{assetName}.asset");
    }
}
