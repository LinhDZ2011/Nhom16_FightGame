using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;

public class StageSelect : MonoBehaviour
{
    private Text modeBtnText;
    private Text diffBtnText;
    private GameObject diffBtnObj;

    void Start()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Font uiFont = null;
        Text sampleText = canvas.GetComponentInChildren<Text>(true);
        if (sampleText != null) uiFont = sampleText.font;

        // Back button (top-left)
        CreateTopButton(canvas.transform, uiFont, "BackToSelectCharBtn", "< BACK",
            new Vector2(0f, 1f), new Vector2(105f, -55f), new Vector2(150f, 48f),
            () => SceneManager.LoadScene("SelectCharacter"), out _);

        // Mode toggle button (top-right)
        CreateTopButton(canvas.transform, uiFont, "GameModeBtn", "",
            new Vector2(1f, 1f), new Vector2(-150f, -55f), new Vector2(240f, 48f),
            ToggleGameMode, out modeBtnText);

        // Difficulty toggle button (top-right below Mode)
        diffBtnObj = CreateTopButton(canvas.transform, uiFont, "DifficultyBtn", "",
            new Vector2(1f, 1f), new Vector2(-150f, -112f), new Vector2(240f, 44f),
            CycleDifficulty, out diffBtnText);

        RefreshModeAndDifficultyUI();
        UIButtonEffect.AttachToAllButtons(canvas.transform);
    }

    GameObject CreateTopButton(Transform parent, Font uiFont, string name, string label,
        Vector2 anchor, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick, out Text txtOut)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);
        Outline ol = obj.AddComponent<Outline>();
        ol.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
        ol.effectDistance = new Vector2(2f, -2f);

        Button btn = obj.AddComponent<Button>();
        btn.onClick.AddListener(onClick);

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(obj.transform, false);
        RectTransform btRt = txtObj.AddComponent<RectTransform>();
        btRt.anchorMin = Vector2.zero;
        btRt.anchorMax = Vector2.one;
        btRt.sizeDelta = Vector2.zero;
        txtOut = txtObj.AddComponent<Text>();
        txtOut.font = uiFont;
        txtOut.fontSize = 20;
        txtOut.fontStyle = FontStyle.Italic;
        txtOut.alignment = TextAnchor.MiddleCenter;
        txtOut.color = Color.white;
        txtOut.text = label;
        return obj;
    }

    void ToggleGameMode()
    {
        int mode = PlayerPrefs.GetInt("GameMode", 0);
        mode = (mode == 0) ? 1 : 0;
        PlayerPrefs.SetInt("GameMode", mode);
        PlayerPrefs.Save();
        RefreshModeAndDifficultyUI();
    }

    void CycleDifficulty()
    {
        int diff = (PlayerPrefs.GetInt("AIDifficulty", 1) + 1) % 3;
        PlayerPrefs.SetInt("AIDifficulty", diff);
        PlayerPrefs.Save();
        RefreshModeAndDifficultyUI();
    }

    void RefreshModeAndDifficultyUI()
    {
        int mode = PlayerPrefs.GetInt("GameMode", 0);
        if (modeBtnText != null)
        {
            modeBtnText.text = mode == 1 ? "MODE : 2P LOCAL" : "MODE : 1P VS CPU";
        }
        if (diffBtnObj != null)
        {
            diffBtnObj.SetActive(mode == 0);
        }
        int diff = PlayerPrefs.GetInt("AIDifficulty", 1);
        if (diffBtnText != null)
        {
            string dLabel = diff == 0 ? "EASY" : (diff == 2 ? "HARD" : "NORMAL");
            diffBtnText.text = "AI : " + dLabel;
        }
    }

    public void SelectStage(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
