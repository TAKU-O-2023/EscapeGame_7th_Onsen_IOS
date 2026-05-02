using System.Collections;
using System.Collections.Generic;
using Save;
using Stage;
using Stage.Object;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndTransition : MonoBehaviour
{
    /// <summary>
    /// セーブデータの管理
    /// </summary>
    public Save.SaveManager SaveManagerInstance;

    void Update()
    {
        //ダイアログがあるならクリック操作しない
        if (UI.Dialog.DialogManager.GetInstance().IsDialogEnable())
        {
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            //クリック地点からレイを作成する
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            //最大距離
            const float maxDistance = 600;
            //レイの先にオブジェクトがある
            if (Physics.Raycast(ray, out hit, maxDistance))
            {
                //レイにヒットしたオブジェクト
                GameObject hitObject = hit.collider.gameObject;
                //存在しないなら処理しない
                if (hitObject == null)
                {
                    Debug.Log("NO");
                    return;
                }
                var objectBase = hitObject.GetComponent<ObjectBase>();
                if (objectBase == null)
                {
                    Debug.Log("NO");
                    return;
                }
                if (hitObject.tag == "End")
{
                    var save = GameManager.GetInstance().SaveManagerInstance.SaveDataInstance;
                    SceneManager.LoadScene("ED_New");

/*エラー出るため一度無効化
                    // 条件1：ゲームクリア条件（例：エンディング到達）
                    bool clearCondition1 =
                        save.GetFlagNum(SaveData.SaveFlag.GET_TAKE) == 1 &
                save.GetFlagNum(SaveData.SaveFlag.GET_NEGAIFUDA) == 1 &
                save.GetFlagNum(SaveData.SaveFlag.GET_NEGAIFUDA2) == 1;
                        ;
    PlayerPrefs.SetInt("GameClear1", clearCondition1 ? 1 : 0);

    // 条件2：真のクリア条件（例：特定のフラグ3つがすべて成立）
    bool clearCondition2 =
        save.GetFlagNum(SaveData.SaveFlag.GET_KAGAMI) == 1;
                    Debug.Log(clearCondition1);
Debug.Log(clearCondition2);

    PlayerPrefs.SetInt("GameClear2", clearCondition2 ? 1 : 0);

    PlayerPrefs.Save(); // 忘れずに確定保存

    SceneManager.LoadScene("ED_New");
*/
}
            }
        }
    }
}
