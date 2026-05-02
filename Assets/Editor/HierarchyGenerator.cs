using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Stage;
using ObjectAssets; // ScriptableObject namespace

public class RoomHierarchyGenerator : EditorWindow
{
    private GameObject original;
    private int currentID = 0;

    private const float X_OFFSET = -15f;
    private const float Y_OFFSET = 25f; // 正の値（あとで -Y にする）
    private const int ROOMS_PER_ROW = 10;

    private Dictionary<string, GameObject> createdRooms = new Dictionary<string, GameObject>();

    [MenuItem("Tools/Room Generator Ordered")]
    public static void ShowWindow()
    {
        GetWindow<RoomHierarchyGenerator>("Room Generator Ordered");
    }

    private void OnGUI()
    {
        GUILayout.Label("Room Generator (ID Ordered Grid)", EditorStyles.boldLabel);
        original = (GameObject)EditorGUILayout.ObjectField("Original Room Prefab", original, typeof(GameObject), true);

        if (GUILayout.Button("Generate"))
        {
            if (original == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign the original prefab", "OK");
                return;
            }
            GenerateRooms();
        }
    }

    private void GenerateRooms()
    {
        currentID = 1;
        createdRooms.Clear();

        Sprite[] sprites = Resources.LoadAll<Sprite>("Room");
        List<string> names = new List<string>();
        foreach (var s in sprites)
            names.Add(s.name);

        names.Sort((a, b) => a.CompareTo(b));

        for (int i = 0; i < names.Count; i++)
        {
            int row = i / ROOMS_PER_ROW;
            int col = i % ROOMS_PER_ROW;

            float x = col * X_OFFSET;
            float y = -row * Y_OFFSET; // ✅ 下に移動するように修正

            string name = names[i];
            GameObject obj = CreateRoom(name, new Vector3(x, y, 0f));

            if (obj != null)
            {
                createdRooms[name] = obj;
                CreateEnterRoomAsset(name, obj.GetComponent<RoomManager>().ID);
            }
        }

        EditorUtility.DisplayDialog("Completed", $"{createdRooms.Count} rooms generated.", "OK");
    }

    private GameObject CreateRoom(string name, Vector3 position)
    {
        GameObject obj = PrefabUtility.IsPartOfPrefabAsset(original)
            ? (GameObject)PrefabUtility.InstantiatePrefab(original)
            : Instantiate(original);

        obj.name = name;
        obj.transform.SetParent(null);
        obj.transform.position = position;
        Undo.RegisterCreatedObjectUndo(obj, "Create Room");

        RoomManager rm = obj.GetComponent<RoomManager>();
        if (rm != null)
        {
            int assignedID = currentID - 1; // ← ここで0始まりに補正
            rm.ID = assignedID;
            Debug.Log($"Room: {name}, Assigned ID: {assignedID}");
            currentID++; // カウントは継続
        }

        Transform main = obj.transform.Find("Main");
        if (main != null)
        {
            var sr = main.GetComponent<SpriteRenderer>();
            var sprite = Resources.Load<Sprite>($"Room/{name}");
            if (sr != null && sprite != null)
                sr.sprite = sprite;
        }

        return obj;
    }

    private void CreateEnterRoomAsset(string roomName, int roomID)
    {
        ObjectAssetEnterRoom asset = ScriptableObject.CreateInstance<ObjectAssetEnterRoom>();
        asset.RoomID = roomID;

        string path = $"Assets/Resources/ObjectData/Ido/{roomName}.asset";
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
    }
}
