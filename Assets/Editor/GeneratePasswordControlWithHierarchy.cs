using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using ObjectAssets;
using ObjectAssets.Condition;
using Stage.Object;
using Save;

public class GeneratePasswordControlWithHierarchy : EditorWindow
{
    private GameObject baseHierarchyRoot;
    private string fiveDigitCode = "11111";
    private int flagCount = 2;
    private int inputCount = 4;

    [MenuItem("Tools/Nazo Generator")]
    public static void ShowWindow()
    {
        GetWindow<GeneratePasswordControlWithHierarchy>("Nazo Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("謎の自動生成", EditorStyles.boldLabel);
        fiveDigitCode = EditorGUILayout.TextField("5桁コード", fiveDigitCode);
        flagCount = EditorGUILayout.IntField("フラグ数", flagCount);
        inputCount = EditorGUILayout.IntField("入力数", inputCount);
        baseHierarchyRoot = (GameObject)EditorGUILayout.ObjectField("テンプレート（シーン上）", baseHierarchyRoot, typeof(GameObject), true);

        if (GUILayout.Button("自動生成"))
        {
            if (string.IsNullOrEmpty(fiveDigitCode) || baseHierarchyRoot == null)
            {
                EditorUtility.DisplayDialog("エラー", "5桁コードとテンプレートを設定してください", "OK");
                return;
            }

            GenerateConditionFlags();
            GenerateHierarchy();
            EditorUtility.DisplayDialog("完了", "生成が完了しました", "OK");
        }
    }

    private void GenerateConditionFlags()
    {
        string basePath = $"Assets/Resources/Condition/{fiveDigitCode}";
        if (!Directory.Exists(basePath)) Directory.CreateDirectory(basePath);

        for (int i = 1; i <= flagCount; i++)
        {
            string subPath = $"{basePath}/{i}";
            if (!Directory.Exists(subPath)) Directory.CreateDirectory(subPath);

            for (int j = 0; j < inputCount; j++)
            {
                var cond = CreateInstance<ObjectConditionFlag>();
                cond.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"NAZO_{fiveDigitCode}_{i}");
                cond.Comparison = ObjectConditionBase.COMPARISON.EQUAL;
                cond.Num = j;
                AssetDatabase.CreateAsset(cond, $"{subPath}/Password{j}.asset");
            }

            var init = CreateInstance<ObjectAssetFlagControl>();
            init.FlagKind = new[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"NAZO_{fiveDigitCode}_{i}") };
            init.SetNum = 0;
            AssetDatabase.CreateAsset(init, $"{subPath}/Reset.asset");

            var add = CreateInstance<ObjectAssetAddFlagControl>();
            add.FlagKind = new[] { (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"NAZO_{fiveDigitCode}_{i}") };
            add.AddNum = 1;
            AssetDatabase.CreateAsset(add, $"{subPath}/Add.asset");

            var over = CreateInstance<ObjectConditionFlag>();
            over.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"NAZO_{fiveDigitCode}_{i}");
            over.Comparison = ObjectConditionBase.COMPARISON.UPPER;
            over.Num = inputCount - 1;
            AssetDatabase.CreateAsset(over, $"{subPath}/Over10.asset");
        }

        CreateCompletionCondition("Complete", 99);
        CreateCompletionCondition("Complete2", 2);
        CreateCompletionCondition("Uncomplete", 0);
    }

    private void CreateCompletionCondition(string name, int num)
    {
        string basePath = $"Assets/Resources/Condition/{fiveDigitCode}";
        var cond = CreateInstance<ObjectConditionFlag>();
        cond.FlagKind = (SaveData.SaveFlag)System.Enum.Parse(typeof(SaveData.SaveFlag), $"NAZO_{fiveDigitCode}_Complete");
        cond.Comparison = ObjectConditionBase.COMPARISON.EQUAL;
        cond.Num = num;
        AssetDatabase.CreateAsset(cond, $"{basePath}/{name}.asset");
    }

    private void GenerateHierarchy()
    {
        GameObject root = Instantiate(baseHierarchyRoot);
        root.name = $"Nazo_TypeA_{fiveDigitCode}";

        ObjectBase rootBase = root.GetComponent<ObjectBase>();
        var uncompleteFlag = AssetDatabase.LoadAssetAtPath<ObjectConditionFlag>($"Assets/Resources/Condition/{fiveDigitCode}/Uncomplete.asset");
        if (rootBase != null)
        {
            typeof(ObjectBase).GetField("_clickConsitionList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(rootBase, new ObjectConditionBase[] { uncompleteFlag });
        }

        Transform templateGroup = root.transform.Find("Nazo_Object/1");
        Transform objParent = root.transform.Find("Nazo_Object");

        Transform pass = templateGroup.Find("Pass_Touch");
        Transform clear = templateGroup.Find("Clear_Check");

        for (int i = 1; i <= flagCount; i++)
        {
            GameObject group = new GameObject(i.ToString());
            group.transform.SetParent(objParent);

            for (int j = 0; j < inputCount; j++)
            {
                GameObject input = new GameObject((j + 1).ToString());
                input.transform.SetParent(group.transform);
                var baseScript = input.AddComponent<ObjectBase>();
                var condition = AssetDatabase.LoadAssetAtPath<ObjectConditionFlag>($"Assets/Resources/Condition/{fiveDigitCode}/{i}/Password{j}.asset");
                typeof(ObjectBase).GetField("_clickConsitionList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(baseScript, new ObjectConditionBase[] { condition });
            }

            GameObject passCopy = Instantiate(pass.gameObject, group.transform);
            GameObject clearCopy = Instantiate(clear.gameObject, group.transform);

            var add = AssetDatabase.LoadAssetAtPath<ObjectAssetAddFlagControl>($"Assets/Resources/Condition/{fiveDigitCode}/{i}/Add.asset");
            typeof(ObjectBase).GetField("_clickConsitionList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(passCopy.GetComponent<ObjectBase>(), new ObjectConditionBase[] { uncompleteFlag });
            typeof(ObjectBase).GetField("_objectDataList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(passCopy.GetComponent<ObjectBase>(), new ObjectAssetBase[] { add });

            var reset = AssetDatabase.LoadAssetAtPath<ObjectAssetFlagControl>($"Assets/Resources/Condition/{fiveDigitCode}/{i}/Reset.asset");
            var over10 = AssetDatabase.LoadAssetAtPath<ObjectConditionFlag>($"Assets/Resources/Condition/{fiveDigitCode}/{i}/Over10.asset");
            typeof(ObjectBase).GetField("_objectDataList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(clearCopy.GetComponent<AutoPlayObject>(), new ObjectAssetBase[] { reset });
            typeof(AutoPlayObject).GetField("_autoPlayConsitionList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(clearCopy.GetComponent<AutoPlayObject>(), new ObjectConditionBase[] { over10 });
        }

        var completeScript = root.transform.Find("Complete").GetComponent<AutoPlayObject>();
        var completeAsset = AssetDatabase.LoadAssetAtPath<ObjectAssetFlagControl>($"Assets/Resources/Condition/{fiveDigitCode}/Complete.asset");
        typeof(ObjectBase).GetField("_objectDataList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(completeScript, new ObjectAssetBase[] { completeAsset });
        typeof(AutoPlayObject).GetField("_autoPlayConsitionList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(completeScript, new ObjectConditionBase[] { uncompleteFlag });

        DestroyImmediate(templateGroup.gameObject);
        Undo.RegisterCreatedObjectUndo(root, "Create Nazo Puzzle");
    }
}
