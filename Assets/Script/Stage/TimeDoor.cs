using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimeDoor : MonoBehaviour
{
    private Animator animator;
    private bool InDoor;
    private bool isTextShown;

    public GameObject panel;
    public TextMeshProUGUI stageText; // ステージ表示用

    private int stageIndex = 0;
    private int maxStage = 3;

    private bool isSelecting = false; // ステージ選択中かどうか

    void Start()
    {
        animator = GetComponent<Animator>();
        panel.SetActive(false);
        isTextShown = false;
    }

    void Update()
    {
        if (InDoor && !isTextShown)
        {
            panel.SetActive(true);
            isTextShown = true;
        }

        // Enterで選択モード開始
        if (InDoor && Input.GetKeyDown(KeyCode.Return) && !isSelecting)
        {
            isSelecting = true;
            UpdateStageText();
        }

        // ステージ選択操作
        if (isSelecting)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                stageIndex++;
                if (stageIndex > maxStage) stageIndex = 0;
                UpdateStageText();
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                stageIndex--;
                if (stageIndex < 0) stageIndex = maxStage;
                UpdateStageText();
            }

            // 決定
            if (Input.GetKeyDown(KeyCode.Space))
            {
                LoadStage(stageIndex);
            }
        }
    }

    void UpdateStageText()
    {
        stageText.text = "Stage : " + (stageIndex + 1);
    }

    void LoadStage(int index)
    {
        switch (index)
        {
            case 0:
                SceneManager.LoadScene("MainScene");
                break;
            case 1:
                SceneManager.LoadScene("TitleScene");
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InDoor = true;
            GetComponent<Renderer>().material.color = Color.red;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GetComponent<Renderer>().material.color = Color.yellow;
            panel.SetActive(false);
            isTextShown = false;
            InDoor = false;
            isSelecting = false;
            animator.SetBool("doorOpenFlag", false);
        }
    }
}
