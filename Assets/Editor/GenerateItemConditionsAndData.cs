using UnityEngine;
using UnityEditor;
using System.IO;
using Save;
using ObjectAssets;
using ObjectAssets.Condition;

public class GenerateItemConditionsAndData : EditorWindow
{
    [MenuItem("Tools/Item Generator")]
    public static void ShowWindow()
    {
        GetWindow<GenerateItemConditionsAndData>("Item Generator");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Generate All Item Conditions and Data"))
        {
            Generate();
            EditorUtility.DisplayDialog("完了", "全アイテム生成が完了しました", "OK");
        }
    }

    private void Generate()
    {
        var itemSprites = Resources.LoadAll<Sprite>("Item");
        foreach (var sprite in itemSprites)
        {
            string itemName = sprite.name.Split('_')[0];
            GenerateConditionAssets(itemName);
            GenerateObjectAssets(itemName);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void GenerateConditionAssets(string itemName)
    {
        string basePath = $"Assets/Resources/Condition/Item/{itemName}";
        Directory.CreateDirectory(basePath);

        CreateConditionFlag(basePath, $"{itemName}", $"GET_{itemName}", ObjectConditionBase.COMPARISON.EQUAL, 0);
        CreateConditionFlag(basePath, $"{itemName}_GET", $"GET_{itemName}", ObjectConditionBase.COMPARISON.EQUAL, 1);
        CreateConditionFlag(basePath, $"{itemName}_NOUSE", $"USE_{itemName}", ObjectConditionBase.COMPARISON.EQUAL, 0);
        CreateConditionFlag(basePath, $"{itemName}_USE", $"USE_{itemName}", ObjectConditionBase.COMPARISON.EQUAL, 99);
        CreateConditionFlag(basePath, $"{itemName}_USE2", $"USE_{itemName}", ObjectConditionBase.COMPARISON.EQUAL, 2);

        var select = ScriptableObject.CreateInstance<ObjectConditionItemSelect>();
        select.ItemKind = (SaveData.ItemKind)System.Enum.Parse(typeof(SaveData.ItemKind), itemName);
        AssetDatabase.CreateAsset(select, $"{basePath}/{itemName}_SELECT.asset");
    }

    private void CreateConditionFlag(string path, string name, string flag, ObjectConditionBase.COMPARISON comp, int num)
    {
        var cond = ScriptableObject.CreateInstance<ObjectConditionFlag>();
        cond.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), flag);
        cond.Comparison = comp;
        cond.Num = num;
        AssetDatabase.CreateAsset(cond, $"{path}/{name}.asset");
    }

    private void GenerateObjectAssets(string itemName)
    {
        string path = $"Assets/Resources/ObjectData/Item/{itemName}";
        Directory.CreateDirectory(path);

        var get = ScriptableObject.CreateInstance<ObjectAssetFlagControl>();
        get.FlagKind = new[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"GET_{itemName}") };
        get.SetNum = 1;
        AssetDatabase.CreateAsset(get, $"{path}/{itemName}_GET.asset");

        var getList = ScriptableObject.CreateInstance<ObjectAssetItem>();
        getList.ItemKind = (SaveData.ItemKind)System.Enum.Parse(typeof(SaveData.ItemKind), itemName);
        getList.GetOrLose = true;
        AssetDatabase.CreateAsset(getList, $"{path}/{itemName}_GETLIST.asset");

        var loseList = ScriptableObject.CreateInstance<ObjectAssetItem>();
        loseList.ItemKind = (SaveData.ItemKind)System.Enum.Parse(typeof(SaveData.ItemKind), itemName);
        loseList.GetOrLose = false;
        AssetDatabase.CreateAsset(loseList, $"{path}/{itemName}_LOSELIST.asset");

        var useDouble = ScriptableObject.CreateInstance<ObjectAssetFladDoubleAdd>();
        useDouble.FlagKind = new[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"USE_{itemName}") };
        useDouble.AddNum1 = 99;
        useDouble.StageNum = 0;
        useDouble.AddSpan = 3;
        useDouble.SoundKind = SoundManager.SOUND_TYPE.Taiko;
        useDouble.SoundKind2 = SoundManager.SOUND_TYPE.Correct;
        AssetDatabase.CreateAsset(useDouble, $"{path}/{itemName}_USE_DOUBLE.asset");
    }
}
