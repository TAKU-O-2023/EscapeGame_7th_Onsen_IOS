using UnityEngine;

public class ArrangeObjectsInGrid : MonoBehaviour
{
    public GameObject[] objects; // 並べるオブジェクト
    public int columns = 3; // 横の列数
    public int rows = 3;    // 縦の列数
    public float spacingX = 2.0f; // 横の間隔
    public float spacingY = 2.0f; // 縦の間隔

    void Start()
    {
        Arrange();
    }

    void Arrange()
    {
        if (objects == null || objects.Length == 0) return; // オブジェクトがない場合は処理しない

        int count = objects.Length; // オブジェクトの総数
        float totalWidth = (columns - 1) * spacingX; // グリッドの横幅
        float totalHeight = (rows - 1) * spacingY;   // グリッドの縦幅

        float startX = transform.position.x - (totalWidth / 2); // 中央基準のX座標
        float startY = transform.position.y + (totalHeight / 2); // 中央基準のY座標 (上から下へ)

        for (int i = 0; i < count; i++)
        {
            if (objects[i] != null)
            {
                int row = i / columns; // 縦の位置 (行)
                int col = i % columns; // 横の位置 (列)

                float posX = startX + col * spacingX; // X座標 (横方向)
                float posY = startY - row * spacingY; // Y座標 (縦方向)

                objects[i].transform.position = new Vector3(posX, posY, transform.position.z);
            }
        }
    }
}
