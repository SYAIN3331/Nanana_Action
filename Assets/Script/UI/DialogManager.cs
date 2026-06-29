using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    /// <summary>
    /// 会話用キャンバス
    /// </summary>
    public GameObject dialogCanvas;

    /// <summary>
    /// 村人のセリフ用テキストUI
    /// </summary>
    public TMP_Text npcDialogText;

    /// <summary>
    /// プレイヤーのセリフ用テキストUI
    /// </summary>
    //public Text playerDialogText;

    /// <summary>
    /// セリフをキューで管理
    /// </summary>
    private Queue<string> sentences;

    /// <summary>
    /// 会話中かどうかを管理
    /// </summary>
    private bool isTalking = false;

    /// <summary>
    /// プレイヤーの移動スクリプト
    /// </summary>
    [SerializeField] private PlayerMove playerMove;


    /// <summary>
    /// 会話の取得
    /// </summary>
    void Start()
    {
        sentences = new Queue<string>();
    }

    /// <summary>
    /// プレイヤーのスクリプトを停止して会話を始める
    /// </summary>
    public void StartDialogue(string[] lines)
    {

        playerMove.enabled = false;

        Debug.Log(playerMove);

        if (isTalking) return;

        isTalking = true;

        dialogCanvas.SetActive(true);
        
        sentences.Clear();

        foreach(string line in lines)
        {
            sentences.Enqueue(line);
        }

        DisplayNextSentence();
    }

    /// <summary>
    /// テキストの表示
    /// </summary>
    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        npcDialogText.gameObject.SetActive(true); // NPCのテキストUIを表示
        npcDialogText.text = sentences.Dequeue(); // NPCのセリフをセット

    }

    /// <summary>
    /// 会話を終了する処理
    /// </summary>
    public void EndDialogue()
    {
        playerMove.enabled = true;

        dialogCanvas.SetActive(false);
        isTalking = false;
    }

    /// <summary>
    /// Enterキーで次の文章へ移行する処理
    /// </summary>
    void Update()
    {
        if (isTalking && Input.GetKeyDown(KeyCode.Return)) // Enterキーで次の文章へ
        {
            DisplayNextSentence();
        }
    }
}
