using System.Collections.Generic;
using UnityEngine;

public class NpcInteraction : MonoBehaviour
{
    /// <summary>
    /// 話すのUIオブジェクト
    /// </summary>
    public GameObject talkUI;

    /// <summary>
    /// 表示する会話テキストを格納する配列。
    /// </summary>
    private string[] dialogueLines;

    /// <summary>
    /// DialogManagerの取得
    /// </summary>
    [SerializeField]
    private DialogManager dialogManager;

    /// <summary>
    /// CSVファイル名
    /// Resources/Dialog/ の中の名前を書く
    /// </summary>
    [SerializeField]
    private string CsvFilename;

    /// <summary>
    /// 会話可能かのフラグ
    /// </summary>
    private bool canTalk = false;

    /// <summary>
    /// ゲーム開始時に呼び出される処理
    /// </summary>
    private void Start()
    {
        LoadDialogFromCSV();
    }

    /// <summary>
    /// CSVファイルを呼び出し改行などの処理を行う
    /// </summary>
    private void LoadDialogFromCSV()
    {
        TextAsset csvFile = Resources.Load<TextAsset>("Dialog/" + CsvFilename);

        Debug.Log(csvFile);

        if (csvFile == null)
        {
            Debug.LogError("CSV読み込み失敗");
            return;
        }

        // 改行ごとに分割
        string[] lines = csvFile.text.Split('\n');

        List<string> dialogues = new List<string>();

        foreach (string line in lines)
        {
            string cleanedLine = line.Trim();

            if (!string.IsNullOrEmpty(cleanedLine))
            {
                dialogues.Add(cleanedLine);
            }
        }

        dialogueLines = dialogues.ToArray();
    }

    /// <summary>
    /// プレイヤーか確認
    /// </summary>
    /// <param name="other"></param>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            talkUI.SetActive(true);
            canTalk = true;
        }
    }

    /// <summary>
    /// プレイヤーが離れたことを確認
    /// </summary>
    /// <param name="other"></param>
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            talkUI.SetActive(false);
            canTalk = false;
        }
    }

    /// <summary>
    /// 指定されたキーを押したら会話開始
    /// </summary>
    void Update()
    {
        if (canTalk && Input.GetKeyDown(KeyCode.F))
        {
            dialogManager.StartDialogue(dialogueLines);
        }
    }
}
