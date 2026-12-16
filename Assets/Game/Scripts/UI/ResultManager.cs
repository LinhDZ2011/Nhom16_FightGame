using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
public class ResultManager : MonoBehaviour
{
    public GameObject resultPanel;
    public Text resultText;

    public FightingController[] fightingController;
    public OpponentAI[] opponentAI;

    private bool rematchCreated = false;
    private Text scoreSubtitleText;
    private GameObject nextStageBtnObj;
    private GameObject rematchBtnObj;
    private RectTransform backBtnRt;

    private void Awake()
    {
        if (GetComponent<MatchManager>() == null)
        {
            gameObject.AddComponent<MatchManager>();
        }
        StyleResultPanel();
        CreateRematchButtonIfNeeded();
    }

    private void StyleResultPanel()
    {
        if (resultPanel == null) return;

        Transform card = resultPanel.transform.Find("OptionsMenu");
        if (card == null && resultPanel.transform.childCount > 0)
        {
            card = resultPanel.transform.GetChild(0);
        }

        if (card != null)
        {
            Image img = card.GetComponent<Image>();
            if (img == null) img = card.gameObject.AddComponent<Image>();
            img.color = new Color(0.05f, 0.05f, 0.08f, 0.9f);

            Outline ol = card.GetComponent<Outline>();
            if (ol == null) ol = card.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
            ol.effectDistance = new Vector2(3f, -3f);

            if (resultText != null)
            {
                RectTransform rt = resultText.GetComponent<RectTransform>();
                if (rt != null) rt.anchoredPosition = new Vector2(0f, 135f);

                GameObject scoreObj = new GameObject("ScoreText");
                scoreObj.transform.SetParent(card, false);
                RectTransform sRt = scoreObj.AddComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0.5f, 0.5f);
                sRt.anchorMax = new Vector2(0.5f, 0.5f);
                sRt.anchoredPosition = new Vector2(0f, 65f);
                sRt.sizeDelta = new Vector2(400f, 45f);

                scoreSubtitleText = scoreObj.AddComponent<Text>();
                scoreSubtitleText.font = resultText.font;
                scoreSubtitleText.fontSize = 28;
                scoreSubtitleText.fontStyle = FontStyle.Italic;
                scoreSubtitleText.alignment = TextAnchor.MiddleCenter;
                scoreSubtitleText.color = Color.white;
                scoreSubtitleText.text = "";
            }
        }
    }

    private void CreateRematchButtonIfNeeded()
    {
        if (rematchCreated || resultPanel == null)
            return;

        Button backBtn = resultPanel.GetComponentInChildren<Button>(true);
        if (backBtn == null)
            return;

        rematchCreated = true;

        // Position BackToMainMenu slightly lower and create Rematch + NextStage above it
        backBtnRt = backBtn.GetComponent<RectTransform>();
        if (backBtnRt != null)
        {
            backBtnRt.anchoredPosition = new Vector2(backBtnRt.anchoredPosition.x, -115f);
        }

        rematchBtnObj = Instantiate(backBtn.gameObject, backBtn.transform.parent);
        rematchBtnObj.name = "RematchButton";
        RectTransform rematchRt = rematchBtnObj.GetComponent<RectTransform>();
        if (rematchRt != null && backBtnRt != null)
        {
            rematchRt.anchoredPosition = new Vector2(backBtnRt.anchoredPosition.x, -30f);
        }

        Text rematchLabel = rematchBtnObj.GetComponentInChildren<Text>(true);
        if (rematchLabel != null)
        {
            rematchLabel.text = "REMATCH";
        }

        Button rematchBtn = rematchBtnObj.GetComponent<Button>();
        if (rematchBtn != null)
        {
            rematchBtn.onClick = new Button.ButtonClickedEvent();
            rematchBtn.onClick.AddListener(Rematch);
        }

        nextStageBtnObj = Instantiate(backBtn.gameObject, backBtn.transform.parent);
        nextStageBtnObj.name = "NextStageButton";
        RectTransform nextRt = nextStageBtnObj.GetComponent<RectTransform>();
        if (nextRt != null && backBtnRt != null)
        {
            nextRt.anchoredPosition = new Vector2(backBtnRt.anchoredPosition.x, 15f);
        }
        Text nextLabel = nextStageBtnObj.GetComponentInChildren<Text>(true);
        if (nextLabel != null)
        {
            nextLabel.text = "NEXT STAGE";
        }
        Button nextBtn = nextStageBtnObj.GetComponent<Button>();
        if (nextBtn != null)
        {
            nextBtn.onClick = new Button.ButtonClickedEvent();
            nextBtn.onClick.AddListener(LoadNextStage);
        }
        nextStageBtnObj.SetActive(false);

        UIButtonEffect.AttachToAllButtons(resultPanel.transform);
    }

    public void ShowFinalResult(string result, bool isWin = true, string roundScore = "")
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
        if (resultText != null)
        {
            resultText.text = result;
            resultText.color = isWin ? new Color(1f, 0.84f, 0.0f) : new Color(1f, 0.2f, 0.2f);
        }
        if (scoreSubtitleText != null)
        {
            bool is2P = PlayerPrefs.GetInt("GameMode", 0) == 1;
            string streakInfo = !is2P ? ("   |   WIN STREAK : " + PlayerPrefs.GetInt("WinStreak", 0)) : "";
            scoreSubtitleText.text = (string.IsNullOrEmpty(roundScore) ? "" : "ROUNDS :  " + roundScore) + streakInfo;
        }

        string nextScene = GetNextStageName();
        bool showNext = isWin && !string.IsNullOrEmpty(nextScene);
        if (nextStageBtnObj != null) nextStageBtnObj.SetActive(showNext);
        if (rematchBtnObj != null)
        {
            RectTransform rt = rematchBtnObj.GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = new Vector2(0f, showNext ? -65f : -30f);
        }
        if (backBtnRt != null)
        {
            backBtnRt.anchoredPosition = new Vector2(0f, showNext ? -145f : -115f);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    string GetNextStageName()
    {
        string current = SceneManager.GetActiveScene().name;
        if (current == "Map1") return "Map2";
        if (current == "Map2") return "Map3";
        return "";
    }

    public void LoadNextStage()
    {
        string next = GetNextStageName();
        if (!string.IsNullOrEmpty(next))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(next);
        }
    }

    public void Rematch()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
