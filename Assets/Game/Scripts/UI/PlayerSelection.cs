using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerSelection : MonoBehaviour
{
    public GameObject playerCharacters;
    public Text characterNameText;
    private GameObject[] allCharacters;
    private int currentIndex = 0;

    private Text fighterStyleText;
    private Text fighterStatsText;

    void Start()
    {
        allCharacters = new GameObject[playerCharacters.transform.childCount];

        for (int i = 0; i < playerCharacters.transform.childCount; i++)
        {
            allCharacters[i] = playerCharacters.transform.GetChild(i).gameObject;
            allCharacters[i].SetActive(false);
        }

        if(PlayerPrefs.HasKey("SelectedCharacterIndex"))
        {
            currentIndex = PlayerPrefs.GetInt("SelectedCharacterIndex");
        }

        if (SceneManager.GetActiveScene().name == "SelectCharacter")
        {
            BuildSelectCharacterUI();
        }

        ShowCurrentCharacters();
    }

    void BuildSelectCharacterUI()
    {
        Canvas canvas = characterNameText != null ? characterNameText.canvas : FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Font uiFont = characterNameText != null && characterNameText.font != null
            ? characterNameText.font
            : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 1. Fighter Info Card (bottom-left)
        GameObject card = new GameObject("FighterInfoCard");
        card.transform.SetParent(canvas.transform, false);
        RectTransform cRt = card.AddComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0f, 0f);
        cRt.anchorMax = new Vector2(0f, 0f);
        cRt.anchoredPosition = new Vector2(210f, 115f);
        cRt.sizeDelta = new Vector2(360f, 125f);

        Image cBg = card.AddComponent<Image>();
        cBg.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);
        Outline cOl = card.AddComponent<Outline>();
        cOl.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
        cOl.effectDistance = new Vector2(2.5f, -2.5f);

        GameObject styleObj = new GameObject("StyleText");
        styleObj.transform.SetParent(card.transform, false);
        RectTransform sRt = styleObj.AddComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 0.55f);
        sRt.anchorMax = new Vector2(1f, 0.95f);
        sRt.offsetMin = new Vector2(16f, 0f);
        sRt.offsetMax = new Vector2(-16f, 0f);
        fighterStyleText = styleObj.AddComponent<Text>();
        fighterStyleText.font = uiFont;
        fighterStyleText.fontSize = 22;
        fighterStyleText.fontStyle = FontStyle.Italic;
        fighterStyleText.alignment = TextAnchor.MiddleLeft;
        fighterStyleText.color = new Color(1f, 0.84f, 0f);

        GameObject statsObj = new GameObject("StatsText");
        statsObj.transform.SetParent(card.transform, false);
        RectTransform stRt = statsObj.AddComponent<RectTransform>();
        stRt.anchorMin = new Vector2(0f, 0.08f);
        stRt.anchorMax = new Vector2(1f, 0.55f);
        stRt.offsetMin = new Vector2(16f, 0f);
        stRt.offsetMax = new Vector2(-16f, 0f);
        fighterStatsText = statsObj.AddComponent<Text>();
        fighterStatsText.font = uiFont;
        fighterStatsText.fontSize = 17;
        fighterStatsText.lineSpacing = 1.25f;
        fighterStatsText.alignment = TextAnchor.UpperLeft;
        fighterStatsText.color = Color.white;

        // 2. Back Button (top-left)
        GameObject backObj = new GameObject("BackToMainMenuBtn");
        backObj.transform.SetParent(canvas.transform, false);
        RectTransform bRt = backObj.AddComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0f, 1f);
        bRt.anchorMax = new Vector2(0f, 1f);
        bRt.anchoredPosition = new Vector2(105f, -55f);
        bRt.sizeDelta = new Vector2(150f, 48f);

        Image bImg = backObj.AddComponent<Image>();
        bImg.color = new Color(0.08f, 0.08f, 0.12f, 0.88f);
        Outline bOl = backObj.AddComponent<Outline>();
        bOl.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
        bOl.effectDistance = new Vector2(2f, -2f);

        Button bBtn = backObj.AddComponent<Button>();
        bBtn.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

        GameObject bTxtObj = new GameObject("Text");
        bTxtObj.transform.SetParent(backObj.transform, false);
        RectTransform btRt = bTxtObj.AddComponent<RectTransform>();
        btRt.anchorMin = Vector2.zero;
        btRt.anchorMax = Vector2.one;
        btRt.sizeDelta = Vector2.zero;
        Text bTxt = bTxtObj.AddComponent<Text>();
        bTxt.font = uiFont;
        bTxt.fontSize = 22;
        bTxt.fontStyle = FontStyle.Italic;
        bTxt.alignment = TextAnchor.MiddleCenter;
        bTxt.color = Color.white;
        bTxt.text = "< BACK";

        UIButtonEffect.AttachToAllButtons(canvas.transform);
    }

    void ShowCurrentCharacters()
    {
        foreach (GameObject character in allCharacters)
        {
            character.SetActive(false);
        }

        if (currentIndex >= 0 && currentIndex < allCharacters.Length)
        {
            allCharacters[currentIndex].SetActive(true);

            if (characterNameText != null)
            {
                characterNameText.text = allCharacters[currentIndex].name.ToUpper();
            }

            UpdateFighterInfoCard(allCharacters[currentIndex].name);

            // In SelectCharacter scene, disable FightingController so preview character does not react to inputs
            // In battle scenes (Map1, Map2, Map3), ensure FightingController is enabled
            bool isSelectionScene = SceneManager.GetActiveScene().name == "SelectCharacter";
            FightingController fc = allCharacters[currentIndex].GetComponent<FightingController>();
            if (fc != null)
            {
                fc.enabled = !isSelectionScene;
            }
        }
    }

    void UpdateFighterInfoCard(string fighterName)
    {
        if (fighterStyleText == null || fighterStatsText == null) return;

        string upper = fighterName.ToUpper();
        if (upper.Contains("HWORANG"))
        {
            fighterStyleText.text = "TAEKWONDO STRIKER";
            fighterStatsText.text = "POWER :  *****\nSPEED :  ******";
        }
        else if (upper.Contains("KING"))
        {
            fighterStyleText.text = "PRO WRESTLING POWER";
            fighterStatsText.text = "POWER :  ******\nSPEED :  ****";
        }
        else if (upper.Contains("EDDY"))
        {
            fighterStyleText.text = "CAPOEIRA ACROBAT";
            fighterStatsText.text = "POWER :  ****\nSPEED :  ******";
        }
        else
        {
            fighterStyleText.text = "MARTIAL ARTIST";
            fighterStatsText.text = "POWER :  *****\nSPEED :  *****";
        }
    }

    public void NextCharacter()
    {
        currentIndex = (currentIndex - 1 + allCharacters.Length) % allCharacters.Length;

        ShowCurrentCharacters();
    }   

    public void PreviousCharacter()
    {
        currentIndex = (currentIndex + 1) % allCharacters.Length;
        ShowCurrentCharacters();
    }

    public void OnYesButtonClick(string sceneName)
    {
        PlayerPrefs.SetInt("SelectedCharacterIndex", currentIndex);
        PlayerPrefs.Save();

        SceneManager.LoadScene(sceneName);
    }



}
