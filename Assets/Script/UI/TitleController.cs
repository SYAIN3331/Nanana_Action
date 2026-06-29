using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

/// <summary>
/// タイトルを管理するクラス
/// </summary>
public class TitleController : MonoBehaviour
{

    /// <summary>
    /// 入力処理
    /// </summary>
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return))
        {
            SwitchScene();
            Debug.Log("押された");
        }
    }

    /// <summary>
    /// どのシーンに移動するか
    /// </summary>
    public void SwitchScene()
    {
        SceneManager.LoadScene("Stage1Scene", LoadSceneMode.Single);
    }
}
