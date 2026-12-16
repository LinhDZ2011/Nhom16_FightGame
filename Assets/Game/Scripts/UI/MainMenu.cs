using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject selectCharacterAndStageMenu;
    public GameObject optionMenu;
    public GameObject controlsMenu;

    private Text volumeValueText;
    private Text bgmBtnText;
    private GameObject aboutMenu;

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;
        BGMManager.EnsureExists();

        mainMenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlsMenu.SetActive(false);

        StylePanel(mainMenu, false);
        StylePanel(selectCharacterAndStageMenu, true);
        StylePanel(optionMenu, true);
        StylePanel(controlsMenu, true);

        BuildWinStreakBadge();
        BuildVolumeSlider(savedVolume);
        BuildBGMToggleInOptions();
        BuildAboutMenuAndButton();
        UpgradeControlsMenu();
        UIButtonEffect.AttachToAllButtons(transform.root);
    }

    void BuildWinStreakBadge()
    {
        if (mainMenu == null) return;
        int bestStreak = PlayerPrefs.GetInt("BestWinStreak", 0);
        int curStreak = PlayerPrefs.GetInt("WinStreak", 0);

        Font uiFont = null;
        Text sampleText = mainMenu.GetComponentInChildren<Text>(true);
        if (sampleText != null) uiFont = sampleText.font;

        GameObject badge = new GameObject("WinStreakBadge");
        badge.transform.SetParent(mainMenu.transform, false);
        RectTransform rt = badge.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 30f);
        rt.sizeDelta = new Vector2(460f, 36f);

        Text txt = badge.AddComponent<Text>();
        txt.font = uiFont;
        txt.fontSize = 20;
        txt.fontStyle = FontStyle.Italic;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1f, 0.84f, 0f, 0.95f);
        txt.text = "WIN STREAK : " + curStreak + "   |   BEST : " + bestStreak;
        Outline ol = badge.AddComponent<Outline>();
        ol.effectColor = Color.black;
        ol.effectDistance = new Vector2(2f, -2f);
    }

    void BuildBGMToggleInOptions()
    {
        if (optionMenu == null) return;

        Transform controlsBtn = optionMenu.transform.Find("Controls");
        if (controlsBtn != null)
        {
            RectTransform rt = controlsBtn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -20f);
                rt.sizeDelta = new Vector2(360f, 54f);
            }
        }
        Transform backBtn = optionMenu.transform.Find("Back");
        if (backBtn != null)
        {
            RectTransform rt = backBtn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -160f);
                rt.sizeDelta = new Vector2(360f, 54f);
            }
        }

        Font uiFont = null;
        Text sampleText = optionMenu.GetComponentInChildren<Text>(true);
        if (sampleText != null) uiFont = sampleText.font;

        GameObject bgmObj = new GameObject("BGMToggleBtn");
        bgmObj.transform.SetParent(optionMenu.transform, false);
        RectTransform bRt = bgmObj.AddComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0.5f, 0.5f);
        bRt.anchorMax = new Vector2(0.5f, 0.5f);
        bRt.anchoredPosition = new Vector2(0f, 45f);
        bRt.sizeDelta = new Vector2(360f, 54f);

        Image img = bgmObj.AddComponent<Image>();
        img.color = new Color(0.1f, 0.1f, 0.14f, 0.92f);
        Outline ol = bgmObj.AddComponent<Outline>();
        ol.effectColor = new Color(1f, 0.84f, 0f, 0.85f);
        ol.effectDistance = new Vector2(2f, -2f);

        Button btn = bgmObj.AddComponent<Button>();
        btn.onClick.AddListener(ToggleBGM);

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(bgmObj.transform, false);
        RectTransform tRt = txtObj.AddComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.sizeDelta = Vector2.zero;
        bgmBtnText = txtObj.AddComponent<Text>();
        bgmBtnText.font = uiFont;
        bgmBtnText.fontSize = 24;
        bgmBtnText.fontStyle = FontStyle.Italic;
        bgmBtnText.alignment = TextAnchor.MiddleCenter;
        bgmBtnText.color = Color.white;
        RefreshBGMLabel();
    }

    void ToggleBGM()
    {
        if (BGMManager.Instance == null) BGMManager.EnsureExists();
        bool next = !BGMManager.Instance.IsEnabled();
        BGMManager.Instance.SetEnabled(next);
        RefreshBGMLabel();
    }

    void RefreshBGMLabel()
    {
        if (bgmBtnText == null) return;
        bool on = BGMManager.Instance != null ? BGMManager.Instance.IsEnabled() : (PlayerPrefs.GetInt("BGMEnabled", 1) == 1);
        bgmBtnText.text = "MUSIC (BGM) : " + (on ? "ON" : "OFF");
    }

    void BuildAboutMenuAndButton()
    {
        if (optionMenu == null) return;

        Font uiFont = null;
        Text sampleText = optionMenu.GetComponentInChildren<Text>(true);
        if (sampleText != null) uiFont = sampleText.font;

        // 1. Add ABOUT button inside OptionsMenu
        GameObject aboutBtnObj = new GameObject("AboutBtn");
        aboutBtnObj.transform.SetParent(optionMenu.transform, false);
        RectTransform abRt = aboutBtnObj.AddComponent<RectTransform>();
        abRt.anchorMin = new Vector2(0.5f, 0.5f);
        abRt.anchorMax = new Vector2(0.5f, 0.5f);
        abRt.anchoredPosition = new Vector2(0f, -88f);
        abRt.sizeDelta = new Vector2(360f, 54f);

        Image abImg = aboutBtnObj.AddComponent<Image>();
        abImg.color = new Color(0.1f, 0.1f, 0.14f, 0.92f);
        Outline abOl = aboutBtnObj.AddComponent<Outline>();
        abOl.effectColor = new Color(1f, 0.84f, 0f, 0.85f);
        abOl.effectDistance = new Vector2(2f, -2f);

        Button abBtn = aboutBtnObj.AddComponent<Button>();
        abBtn.onClick.AddListener(AboutButtonClicked);

        GameObject abTxtObj = new GameObject("Text");
        abTxtObj.transform.SetParent(aboutBtnObj.transform, false);
        RectTransform abtRt = abTxtObj.AddComponent<RectTransform>();
        abtRt.anchorMin = Vector2.zero;
        abtRt.anchorMax = Vector2.one;
        abtRt.sizeDelta = Vector2.zero;
        Text abTxt = abTxtObj.AddComponent<Text>();
        abTxt.font = uiFont;
        abTxt.fontSize = 24;
        abTxt.fontStyle = FontStyle.Italic;
        abTxt.alignment = TextAnchor.MiddleCenter;
        abTxt.color = Color.white;
        abTxt.text = "ABOUT";

        // 2. Build AboutMenu panel matching OptionsMenu frame
        aboutMenu = new GameObject("AboutMenu");
        aboutMenu.transform.SetParent(optionMenu.transform.parent, false);
        RectTransform optRt = optionMenu.GetComponent<RectTransform>();
        RectTransform amRt = aboutMenu.AddComponent<RectTransform>();
        if (optRt != null)
        {
            amRt.anchorMin = optRt.anchorMin;
            amRt.anchorMax = optRt.anchorMax;
            amRt.anchoredPosition = optRt.anchoredPosition;
            amRt.sizeDelta = optRt.sizeDelta;
            amRt.pivot = optRt.pivot;
        }
        StylePanel(aboutMenu, true);

        // Title
        GameObject titleObj = new GameObject("AboutTitle");
        titleObj.transform.SetParent(aboutMenu.transform, false);
        RectTransform tRt = titleObj.AddComponent<RectTransform>();
        tRt.anchorMin = new Vector2(0.5f, 0.5f);
        tRt.anchorMax = new Vector2(0.5f, 0.5f);
        tRt.anchoredPosition = new Vector2(0f, 195f);
        tRt.sizeDelta = new Vector2(560f, 70f);
        Text titleTxt = titleObj.AddComponent<Text>();
        titleTxt.font = uiFont;
        titleTxt.fontSize = 44;
        titleTxt.fontStyle = FontStyle.Italic;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.84f, 0f, 1f);
        titleTxt.text = "ABOUT";
        Outline titleOl = titleObj.AddComponent<Outline>();
        titleOl.effectColor = Color.black;
        titleOl.effectDistance = new Vector2(3f, -3f);

        // Subtitle
        GameObject subObj = new GameObject("AboutSubtitle");
        subObj.transform.SetParent(aboutMenu.transform, false);
        RectTransform subRt = subObj.AddComponent<RectTransform>();
        subRt.anchorMin = new Vector2(0.5f, 0.5f);
        subRt.anchorMax = new Vector2(0.5f, 0.5f);
        subRt.anchoredPosition = new Vector2(0f, 128f);
        subRt.sizeDelta = new Vector2(560f, 40f);
        Text subTxt = subObj.AddComponent<Text>();
        subTxt.font = uiFont;
        subTxt.fontSize = 22;
        subTxt.fontStyle = FontStyle.Italic;
        subTxt.alignment = TextAnchor.MiddleCenter;
        subTxt.color = new Color(0.85f, 0.85f, 0.9f, 1f);
        subTxt.text = "NHÓM 16  •  THÀNH VIÊN THỰC HIỆN";

        // Member rows
        CreateControlRow(aboutMenu.transform, uiFont, "2312582", "TRƯƠNG BẢO BẢO", 45f);
        CreateControlRow(aboutMenu.transform, uiFont, "2312664", "HOÀNG TRỊNH VIỆT LINH", -20f);

        // Back button inside AboutMenu
        GameObject backObj = new GameObject("AboutBackBtn");
        backObj.transform.SetParent(aboutMenu.transform, false);
        RectTransform bkRt = backObj.AddComponent<RectTransform>();
        bkRt.anchorMin = new Vector2(0.5f, 0.5f);
        bkRt.anchorMax = new Vector2(0.5f, 0.5f);
        bkRt.anchoredPosition = new Vector2(0f, -165f);
        bkRt.sizeDelta = new Vector2(360f, 60f);

        Image bkImg = backObj.AddComponent<Image>();
        bkImg.color = new Color(0.1f, 0.1f, 0.14f, 0.92f);
        Outline bkOl = backObj.AddComponent<Outline>();
        bkOl.effectColor = new Color(1f, 0.84f, 0f, 0.85f);
        bkOl.effectDistance = new Vector2(2f, -2f);

        Button bkBtn = backObj.AddComponent<Button>();
        bkBtn.onClick.AddListener(BackButtonClicked);

        GameObject bkTxtObj = new GameObject("Text");
        bkTxtObj.transform.SetParent(backObj.transform, false);
        RectTransform bktRt = bkTxtObj.AddComponent<RectTransform>();
        bktRt.anchorMin = Vector2.zero;
        bktRt.anchorMax = Vector2.one;
        bktRt.sizeDelta = Vector2.zero;
        Text bkTxt = bkTxtObj.AddComponent<Text>();
        bkTxt.font = uiFont;
        bkTxt.fontSize = 24;
        bkTxt.fontStyle = FontStyle.Italic;
        bkTxt.alignment = TextAnchor.MiddleCenter;
        bkTxt.color = Color.white;
        bkTxt.text = "BACK";

        aboutMenu.SetActive(false);
    }

    void StylePanel(GameObject panel, bool addGoldBorder)
    {
        if (panel == null) return;
        Image img = panel.GetComponent<Image>();
        if (img == null) img = panel.AddComponent<Image>();
        img.color = new Color(0.05f, 0.05f, 0.08f, 0.84f);

        if (addGoldBorder)
        {
            Outline ol = panel.GetComponent<Outline>();
            if (ol == null) ol = panel.AddComponent<Outline>();
            ol.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
            ol.effectDistance = new Vector2(3f, -3f);
        }
    }

    void UpgradeControlsMenu()
    {
        if (controlsMenu == null) return;

        Font uiFont = null;
        Text[] texts = controlsMenu.GetComponentsInChildren<Text>(true);
        foreach (Text t in texts)
        {
            if (t.font != null) uiFont = t.font;
            // Keep button labels untouched; hide old monolithic text block
            if (t.GetComponentInParent<Button>() == null && !t.gameObject.name.Contains("Title"))
            {
                t.gameObject.SetActive(false);
            }
        }

        // Title
        GameObject titleObj = new GameObject("ControlsTitle");
        titleObj.transform.SetParent(controlsMenu.transform, false);
        RectTransform titleRt = titleObj.AddComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 0.5f);
        titleRt.anchorMax = new Vector2(0.5f, 0.5f);
        titleRt.anchoredPosition = new Vector2(0f, 195f);
        titleRt.sizeDelta = new Vector2(500f, 70f);
        Text titleTxt = titleObj.AddComponent<Text>();
        titleTxt.font = uiFont;
        titleTxt.fontSize = 48;
        titleTxt.fontStyle = FontStyle.Italic;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = new Color(1f, 0.84f, 0f, 1f);
        titleTxt.text = "CONTROLS";
        Outline titleOl = titleObj.AddComponent<Outline>();
        titleOl.effectColor = Color.black;
        titleOl.effectDistance = new Vector2(3f, -3f);

        string[,] rows = new string[,]
        {
            { "MOVE", "W / A / S / D   (ARROWS)" },
            { "ATTACK 1 - 4", "[ 1 ]   [ 2 ]   [ 3 ]   [ 4 ]" },
            { "FINISHER (RAGE 100%)", "[ R ]  or  [ F ]" },
            { "DODGE", "[ E ]" },
            { "GUARD / BLOCK", "[ SPACE ]  or  [ SHIFT ]" },
            { "PAUSE", "[ ESC ]" }
        };

        float startY = 125f;
        float stepY = -48f;
        for (int i = 0; i < rows.GetLength(0); i++)
        {
            CreateControlRow(controlsMenu.transform, uiFont, rows[i, 0], rows[i, 1], startY + i * stepY);
        }

        Transform backBtn = controlsMenu.transform.Find("Back");
        if (backBtn != null)
        {
            RectTransform rt = backBtn.GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = new Vector2(0f, -185f);
        }
    }

    void CreateControlRow(Transform parent, Font uiFont, string actionLabel, string keycapLabel, float posY)
    {
        GameObject row = new GameObject("Row_" + actionLabel);
        row.transform.SetParent(parent, false);
        RectTransform rowRt = row.AddComponent<RectTransform>();
        rowRt.anchorMin = new Vector2(0.5f, 0.5f);
        rowRt.anchorMax = new Vector2(0.5f, 0.5f);
        rowRt.anchoredPosition = new Vector2(0f, posY);
        rowRt.sizeDelta = new Vector2(620f, 44f);

        Image rowBg = row.AddComponent<Image>();
        rowBg.color = new Color(1f, 1f, 1f, 0.06f);
        rowBg.raycastTarget = false;

        GameObject leftObj = new GameObject("Action");
        leftObj.transform.SetParent(row.transform, false);
        RectTransform lRt = leftObj.AddComponent<RectTransform>();
        lRt.anchorMin = new Vector2(0f, 0f);
        lRt.anchorMax = new Vector2(0.42f, 1f);
        lRt.offsetMin = new Vector2(18f, 0f);
        lRt.offsetMax = Vector2.zero;
        Text lTxt = leftObj.AddComponent<Text>();
        lTxt.font = uiFont;
        lTxt.fontSize = 22;
        lTxt.fontStyle = FontStyle.Italic;
        lTxt.alignment = TextAnchor.MiddleLeft;
        lTxt.color = new Color(1f, 0.88f, 0.3f);
        lTxt.text = actionLabel;
        lTxt.raycastTarget = false;

        GameObject rightObj = new GameObject("Keys");
        rightObj.transform.SetParent(row.transform, false);
        RectTransform rRt = rightObj.AddComponent<RectTransform>();
        rRt.anchorMin = new Vector2(0.44f, 0.1f);
        rRt.anchorMax = new Vector2(0.97f, 0.9f);
        rRt.sizeDelta = Vector2.zero;
        Image keyBg = rightObj.AddComponent<Image>();
        keyBg.color = new Color(0f, 0f, 0f, 0.55f);
        keyBg.raycastTarget = false;
        Outline keyOl = rightObj.AddComponent<Outline>();
        keyOl.effectColor = new Color(1f, 0.84f, 0f, 0.5f);
        keyOl.effectDistance = new Vector2(1.5f, -1.5f);

        GameObject kTxtObj = new GameObject("KeyText");
        kTxtObj.transform.SetParent(rightObj.transform, false);
        RectTransform ktRt = kTxtObj.AddComponent<RectTransform>();
        ktRt.anchorMin = Vector2.zero;
        ktRt.anchorMax = Vector2.one;
        ktRt.sizeDelta = Vector2.zero;
        Text rTxt = kTxtObj.AddComponent<Text>();
        rTxt.font = uiFont;
        rTxt.fontSize = 20;
        rTxt.fontStyle = FontStyle.Bold;
        rTxt.alignment = TextAnchor.MiddleCenter;
        rTxt.color = Color.white;
        rTxt.text = keycapLabel;
        rTxt.raycastTarget = false;
    }

    void BuildVolumeSlider(float initialVolume)
    {
        if (optionMenu == null) return;

        Transform controlsBtn = optionMenu.transform.Find("Controls");
        if (controlsBtn != null)
        {
            RectTransform rt = controlsBtn.GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, 10f);
        }

        Transform backBtn = optionMenu.transform.Find("Back");
        if (backBtn != null)
        {
            RectTransform rt = backBtn.GetComponent<RectTransform>();
            if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -90f);
        }

        Font uiFont = null;
        Text sampleText = optionMenu.GetComponentInChildren<Text>(true);
        if (sampleText != null) uiFont = sampleText.font;

        GameObject volRoot = new GameObject("VolumeControl");
        volRoot.transform.SetParent(optionMenu.transform, false);
        RectTransform volRt = volRoot.AddComponent<RectTransform>();
        volRt.anchorMin = new Vector2(0.5f, 0.5f);
        volRt.anchorMax = new Vector2(0.5f, 0.5f);
        volRt.anchoredPosition = new Vector2(0f, 115f);
        volRt.sizeDelta = new Vector2(380f, 70f);

        // Label
        GameObject lblObj = new GameObject("VolumeLabel");
        lblObj.transform.SetParent(volRoot.transform, false);
        RectTransform lblRt = lblObj.AddComponent<RectTransform>();
        lblRt.anchorMin = new Vector2(0f, 0.55f);
        lblRt.anchorMax = new Vector2(1f, 1f);
        lblRt.sizeDelta = Vector2.zero;
        volumeValueText = lblObj.AddComponent<Text>();
        volumeValueText.font = uiFont;
        volumeValueText.fontSize = 26;
        volumeValueText.fontStyle = FontStyle.Italic;
        volumeValueText.alignment = TextAnchor.MiddleCenter;
        volumeValueText.color = Color.white;
        volumeValueText.text = "VOLUME : " + Mathf.RoundToInt(initialVolume * 100f) + "%";
        Outline lblOutline = lblObj.AddComponent<Outline>();
        lblOutline.effectColor = Color.black;
        lblOutline.effectDistance = new Vector2(2f, -2f);

        // Slider
        GameObject sliderObj = new GameObject("VolumeSlider");
        sliderObj.transform.SetParent(volRoot.transform, false);
        RectTransform sRt = sliderObj.AddComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0.05f, 0.1f);
        sRt.anchorMax = new Vector2(0.95f, 0.45f);
        sRt.sizeDelta = Vector2.zero;

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(sliderObj.transform, false);
        RectTransform bgRt = bgObj.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.sizeDelta = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = new Color(0.15f, 0.15f, 0.18f, 0.9f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.sizeDelta = new Vector2(-10f, 0f);

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillArea.transform, false);
        RectTransform fRt = fillObj.AddComponent<RectTransform>();
        fRt.anchorMin = Vector2.zero;
        fRt.anchorMax = Vector2.one;
        fRt.sizeDelta = Vector2.zero;
        Image fillImg = fillObj.AddComponent<Image>();
        fillImg.color = new Color(1f, 0.84f, 0f, 1f);

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform haRt = handleArea.AddComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero;
        haRt.anchorMax = Vector2.one;
        haRt.sizeDelta = new Vector2(-10f, 0f);

        GameObject handleObj = new GameObject("Handle");
        handleObj.transform.SetParent(handleArea.transform, false);
        RectTransform hRt = handleObj.AddComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(22f, 28f);
        Image handleImg = handleObj.AddComponent<Image>();
        handleImg.color = Color.white;

        slider.fillRect = fRt;
        slider.handleRect = hRt;
        slider.targetGraphic = handleImg;
        slider.value = initialVolume;

        slider.onValueChanged.AddListener(OnVolumeChanged);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
        if (volumeValueText != null)
        {
            volumeValueText.text = "VOLUME : " + Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    public void PlayButtonClicked()
    {
        mainMenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(true);
    }

    public void OptionButtonClicked()
    {
        mainMenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(true);
        controlsMenu.SetActive(false);
        if (aboutMenu != null) aboutMenu.SetActive(false);
    }

    public void ControlsButtonClicked()
    {
        mainMenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlsMenu.SetActive(true);
        if (aboutMenu != null) aboutMenu.SetActive(false);
    }

    public void AboutButtonClicked()
    {
        mainMenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlsMenu.SetActive(false);
        if (aboutMenu != null) aboutMenu.SetActive(true);
    }

   public void ExitButtonClicked()
    {
        Application.Quit();
    }
    public void BackButtonClicked()
    {
        if (controlsMenu != null && controlsMenu.activeSelf)
        {
            controlsMenu.SetActive(false);
            if (optionMenu != null)
            {
                optionMenu.SetActive(true);
            }
            return;
        }

        if (aboutMenu != null && aboutMenu.activeSelf)
        {
            aboutMenu.SetActive(false);
            if (optionMenu != null)
            {
                optionMenu.SetActive(true);
            }
            return;
        }

        if (mainMenu != null) mainMenu.SetActive(true);
        if (selectCharacterAndStageMenu != null) selectCharacterAndStageMenu.SetActive(false);
        if (optionMenu != null) optionMenu.SetActive(false);
        if (controlsMenu != null) controlsMenu.SetActive(false);
        if (aboutMenu != null) aboutMenu.SetActive(false);
    }
    public void SelectCharacterClicked(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void SelectStageClicked(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}


