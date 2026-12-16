using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MatchManager : MonoBehaviour
{
    public static MatchManager Instance { get; private set; }

    [Header("Round Settings")]
    public int roundsToWin = 2;
    public float roundDuration = 60f;

    public bool IsRoundActive { get; private set; } = false;

    private int currentRound = 1;
    private int playerWins = 0;
    private int opponentWins = 0;
    private float currentTimer;
    private bool isEndingRound = false;

    private ResultManager resultManager;
    private FightingController activePlayer;
    private OpponentAI activeOpponent;

    private Vector3 playerSpawnPos;
    private Quaternion playerSpawnRot;
    private Vector3 opponentSpawnPos;
    private Quaternion opponentSpawnRot;
    private bool spawnsCached = false;

    // Runtime HUD elements
    private Font uiFont;
    private Text timerText;
    private Text bannerText;
    private GameObject bannerObj;
    private Text comboText;
    private GameObject guardBadgeObj;
    private Text playerNameText;
    private Text opponentNameText;
    private Light arenaSpotlight;
    private RectTransform rageFillRect;
    private Image rageFillImg;
    private Text rageLabelText;
    private Image[] playerRoundDots = new Image[2];
    private Image[] opponentRoundDots = new Image[2];

    private int comboCount = 0;
    private float comboResetTimer = 0f;
    private const float ComboWindow = 2.2f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        resultManager = GetComponent<ResultManager>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        BGMManager.EnsureExists();
        CacheFont();
        BuildMatchHUD();
        CreateArenaSpotlight();
        FindActiveFighters();
        UpdateRoundDots();
        StartCoroutine(StartRoundRoutine());
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void Update()
    {
        // Update combo decay
        if (comboCount > 0)
        {
            comboResetTimer -= Time.deltaTime;
            if (comboResetTimer <= 0f)
            {
                comboCount = 0;
                if (comboText != null) comboText.gameObject.SetActive(false);
            }
        }

        // Update guard indicator
        if (guardBadgeObj != null)
        {
            bool blocking = IsRoundActive && activePlayer != null && activePlayer.isBlocking;
            if (guardBadgeObj.activeSelf != blocking)
            {
                guardBadgeObj.SetActive(blocking);
            }
        }

        // Update Rage Bar
        if (rageFillRect != null && activePlayer != null)
        {
            float rageNorm = Mathf.Clamp01(activePlayer.rageMeter / 100f);
            rageFillRect.anchorMax = new Vector2(rageNorm, 1f);
            bool ready = rageNorm >= 1f;
            if (rageFillImg != null)
            {
                rageFillImg.color = ready ? new Color(1f, 0.35f, 0.1f, 1f) : new Color(0.15f, 0.78f, 1f, 0.95f);
            }
            if (rageLabelText != null)
            {
                rageLabelText.text = ready ? "[R] FINISHER READY!" : "RAGE  " + Mathf.RoundToInt(rageNorm * 100f) + "%";
                rageLabelText.color = ready ? new Color(1f, 0.88f, 0.2f) : Color.white;
            }
        }

        // Keep arena spotlight centered over the two fighters
        if (arenaSpotlight != null && activePlayer != null && activeOpponent != null)
        {
            Vector3 mid = (activePlayer.transform.position + activeOpponent.transform.position) * 0.5f;
            arenaSpotlight.transform.position = new Vector3(mid.x, mid.y + 4.5f, mid.z);
        }

        if (!IsRoundActive || isEndingRound)
            return;

        currentTimer -= Time.deltaTime;
        if (currentTimer < 0f) currentTimer = 0f;

        UpdateTimerDisplay();

        if (currentTimer <= 0f)
        {
            StartCoroutine(EndRoundRoutine(false, false));
        }
    }

    void CacheFont()
    {
        if (resultManager != null && resultManager.resultText != null && resultManager.resultText.font != null)
        {
            uiFont = resultManager.resultText.font;
        }
        else
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            }
        }
    }

    void FindActiveFighters()
    {
        GameObject plyGroup = GameObject.Find("PlayerCharacters");
        if (plyGroup != null)
        {
            foreach (Transform child in plyGroup.transform)
            {
                if (child.gameObject.activeInHierarchy)
                {
                    activePlayer = child.GetComponent<FightingController>();
                    break;
                }
            }
        }

        GameObject oppGroup = GameObject.Find("OpponentCharacters");
        if (oppGroup != null)
        {
            foreach (Transform child in oppGroup.transform)
            {
                if (child.gameObject.activeInHierarchy)
                {
                    activeOpponent = child.GetComponent<OpponentAI>();
                    break;
                }
            }
        }

        if (!spawnsCached && activePlayer != null && activeOpponent != null)
        {
            playerSpawnPos = activePlayer.transform.position;
            playerSpawnRot = activePlayer.transform.rotation;
            opponentSpawnPos = activeOpponent.transform.position;
            opponentSpawnRot = activeOpponent.transform.rotation;
            spawnsCached = true;
        }

        if (playerNameText != null && activePlayer != null)
        {
            playerNameText.text = "P1  •  " + activePlayer.gameObject.name.ToUpper();
        }
        if (opponentNameText != null && activeOpponent != null)
        {
            bool is2P = PlayerPrefs.GetInt("GameMode", 0) == 1;
            if (is2P)
            {
                opponentNameText.text = activeOpponent.gameObject.name.ToUpper() + "  •  P2";
            }
            else
            {
                int diff = PlayerPrefs.GetInt("AIDifficulty", 1);
                string diffTag = diff == 0 ? "EASY" : (diff == 2 ? "HARD" : "NORMAL");
                opponentNameText.text = activeOpponent.gameObject.name.ToUpper() + "  •  CPU (" + diffTag + ")";
            }
        }
    }

    public void ShowDamagePopup(Vector3 worldPos, int damage, bool blocked, bool isFinisher = false)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 screenPos = cam.WorldToScreenPoint(worldPos + Vector3.up * 1.9f);
        if (screenPos.z < 0f) return;

        GameObject popObj = new GameObject("DamagePopup");
        popObj.transform.SetParent(transform, false);
        RectTransform rt = popObj.AddComponent<RectTransform>();
        rt.position = screenPos + new Vector3(Random.Range(-18f, 18f), 0f, 0f);
        rt.sizeDelta = new Vector2(280f, 65f);

        Text txt = popObj.AddComponent<Text>();
        txt.font = uiFont;
        txt.fontSize = isFinisher ? 44 : (blocked ? 26 : 34);
        txt.fontStyle = FontStyle.Italic;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.text = isFinisher ? "FINISHER -" + damage + "!" : (blocked ? "BLOCK -" + damage : "-" + damage);
        txt.color = isFinisher ? new Color(1f, 0.35f, 0.1f) : (blocked ? new Color(0.35f, 0.85f, 1f) : new Color(1f, 0.88f, 0.15f));
        txt.raycastTarget = false;

        Outline ol = popObj.AddComponent<Outline>();
        ol.effectColor = Color.black;
        ol.effectDistance = new Vector2(2f, -2f);

        StartCoroutine(AnimateDamagePopup(popObj, rt, txt));
    }

    IEnumerator AnimateDamagePopup(GameObject popObj, RectTransform rt, Text txt)
    {
        float duration = 0.65f;
        float elapsed = 0f;
        Vector3 startPos = rt.position;
        Color startColor = txt.color;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            rt.position = startPos + new Vector3(0f, t * 55f, 0f);
            txt.color = new Color(startColor.r, startColor.g, startColor.b, 1f - t);
            yield return null;
        }

        Destroy(popObj);
    }

    void CreateArenaSpotlight()
    {
        GameObject lightObj = new GameObject("ArenaFighterLight");
        arenaSpotlight = lightObj.AddComponent<Light>();
        arenaSpotlight.type = LightType.Point;
        arenaSpotlight.color = new Color(1f, 0.95f, 0.86f);
        arenaSpotlight.intensity = 2.4f;
        arenaSpotlight.range = 18f;
        arenaSpotlight.transform.position = new Vector3(0f, 4.5f, 0f);
    }

    public void RegisterPlayerHit()
    {
        comboCount++;
        comboResetTimer = ComboWindow;
        if (comboText != null)
        {
            if (comboCount >= 2)
            {
                comboText.gameObject.SetActive(true);
                comboText.text = comboCount + " HITS!";
            }
            else
            {
                comboText.gameObject.SetActive(false);
            }
        }
    }

    public void NotifyFighterKO(bool isPlayer)
    {
        if (!IsRoundActive || isEndingRound)
            return;

        StartCoroutine(EndRoundRoutine(true, isPlayer));
    }

    IEnumerator StartRoundRoutine()
    {
        IsRoundActive = false;
        isEndingRound = false;
        currentTimer = roundDuration;
        comboCount = 0;
        if (comboText != null) comboText.gameObject.SetActive(false);
        UpdateTimerDisplay();

        // Wait 1 frame for OpponentManager / PlayerSelection to activate characters
        yield return null;
        FindActiveFighters();

        string roundLabel = (playerWins == roundsToWin - 1 && opponentWins == roundsToWin - 1)
            ? "FINAL ROUND"
            : "ROUND " + currentRound;

        ShowBanner(roundLabel, new Color(1f, 0.84f, 0f));
        yield return new WaitForSecondsRealtime(1.1f);

        ShowBanner("FIGHT!", new Color(1f, 0.25f, 0.2f));
        IsRoundActive = true;
        yield return new WaitForSecondsRealtime(0.65f);

        HideBanner();
    }

    IEnumerator EndRoundRoutine(bool isKO, bool playerWasKO)
    {
        if (isEndingRound) yield break;
        isEndingRound = true;
        IsRoundActive = false;

        bool playerWonRound;

        if (isKO)
        {
            ShowBanner("K.O.!", new Color(1f, 0.2f, 0.2f));
            Time.timeScale = 0.25f;
            yield return new WaitForSecondsRealtime(1.15f);
            Time.timeScale = 1f;
            playerWonRound = !playerWasKO;
        }
        else
        {
            ShowBanner("TIME OVER!", new Color(1f, 0.84f, 0f));
            yield return new WaitForSecondsRealtime(1.1f);

            float plyPct = activePlayer != null && activePlayer.maxHealth > 0
                ? (float)activePlayer.currentHealth / activePlayer.maxHealth
                : 0f;
            float oppPct = activeOpponent != null && activeOpponent.maxHealth > 0
                ? (float)activeOpponent.currentHealth / activeOpponent.maxHealth
                : 0f;
            playerWonRound = plyPct >= oppPct;
        }

        if (playerWonRound)
        {
            playerWins++;
            ShowBanner("PLAYER WINS ROUND", new Color(0.3f, 1f, 0.4f));
        }
        else
        {
            opponentWins++;
            ShowBanner("OPPONENT WINS ROUND", new Color(1f, 0.35f, 0.35f));
        }

        UpdateRoundDots();
        yield return new WaitForSecondsRealtime(1.4f);
        HideBanner();

        string scoreStr = playerWins + " - " + opponentWins;
        bool is2P = PlayerPrefs.GetInt("GameMode", 0) == 1;

        if (playerWins >= roundsToWin)
        {
            if (!is2P)
            {
                int streak = PlayerPrefs.GetInt("WinStreak", 0) + 1;
                PlayerPrefs.SetInt("WinStreak", streak);
                int best = PlayerPrefs.GetInt("BestWinStreak", 0);
                if (streak > best) PlayerPrefs.SetInt("BestWinStreak", streak);
                PlayerPrefs.Save();
            }
            string winTitle = is2P ? "PLAYER 1 WINS!" : "YOU WIN!";
            if (resultManager != null) resultManager.ShowFinalResult(winTitle, true, scoreStr);
            yield break;
        }

        if (opponentWins >= roundsToWin)
        {
            if (!is2P)
            {
                PlayerPrefs.SetInt("WinStreak", 0);
                PlayerPrefs.Save();
            }
            string loseTitle = is2P ? "PLAYER 2 WINS!" : "YOU LOSE!";
            if (resultManager != null) resultManager.ShowFinalResult(loseTitle, is2P, scoreStr);
            yield break;
        }

        // Reset fighters for the next round
        currentRound++;
        if (activePlayer != null && spawnsCached)
        {
            activePlayer.ResetForNewRound(playerSpawnPos, playerSpawnRot);
        }
        if (activeOpponent != null && spawnsCached)
        {
            activeOpponent.ResetForNewRound(opponentSpawnPos, opponentSpawnRot);
        }

        StartCoroutine(StartRoundRoutine());
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null) return;
        int sec = Mathf.CeilToInt(currentTimer);
        timerText.text = sec.ToString("00");
        timerText.color = sec <= 10 ? new Color(1f, 0.25f, 0.2f) : new Color(1f, 0.88f, 0.2f);
    }

    void UpdateRoundDots()
    {
        Color wonColor = new Color(1f, 0.84f, 0f, 1f);
        Color emptyColor = new Color(0.2f, 0.2f, 0.2f, 0.85f);

        for (int i = 0; i < playerRoundDots.Length; i++)
        {
            if (playerRoundDots[i] != null)
                playerRoundDots[i].color = (i < playerWins) ? wonColor : emptyColor;
        }
        for (int i = 0; i < opponentRoundDots.Length; i++)
        {
            if (opponentRoundDots[i] != null)
                opponentRoundDots[i].color = (i < opponentWins) ? wonColor : emptyColor;
        }
    }

    void ShowBanner(string message, Color color)
    {
        if (bannerObj == null || bannerText == null) return;
        bannerObj.SetActive(true);
        bannerText.text = message;
        bannerText.color = color;
    }

    void HideBanner()
    {
        if (bannerObj != null) bannerObj.SetActive(false);
    }

    void BuildMatchHUD()
    {
        Transform canvasRoot = transform;

        // 1. Top-Center Timer Box
        GameObject timerBox = new GameObject("MatchTimerBox");
        timerBox.transform.SetParent(canvasRoot, false);
        RectTransform timerRt = timerBox.AddComponent<RectTransform>();
        timerRt.anchorMin = new Vector2(0.5f, 1f);
        timerRt.anchorMax = new Vector2(0.5f, 1f);
        timerRt.anchoredPosition = new Vector2(0f, -52f);
        timerRt.sizeDelta = new Vector2(110f, 68f);

        Image timerBg = timerBox.AddComponent<Image>();
        timerBg.color = new Color(0.06f, 0.06f, 0.08f, 0.82f);
        Outline timerBorder = timerBox.AddComponent<Outline>();
        timerBorder.effectColor = new Color(1f, 0.84f, 0f, 0.9f);
        timerBorder.effectDistance = new Vector2(2f, -2f);

        GameObject timerTxtObj = new GameObject("TimerText");
        timerTxtObj.transform.SetParent(timerBox.transform, false);
        RectTransform tTxtRt = timerTxtObj.AddComponent<RectTransform>();
        tTxtRt.anchorMin = Vector2.zero;
        tTxtRt.anchorMax = Vector2.one;
        tTxtRt.sizeDelta = Vector2.zero;
        timerText = timerTxtObj.AddComponent<Text>();
        timerText.font = uiFont;
        timerText.fontSize = 40;
        timerText.fontStyle = FontStyle.Italic;
        timerText.alignment = TextAnchor.MiddleCenter;
        timerText.text = "60";

        // 2. Round Win Dots & Fighter Names (Player left, Opponent right)
        for (int i = 0; i < 2; i++)
        {
            playerRoundDots[i] = CreateRoundDot("PlayerDot_" + i, canvasRoot, new Vector2(0f, 1f), new Vector2(110f + i * 32f, -108f));
            opponentRoundDots[i] = CreateRoundDot("OpponentDot_" + i, canvasRoot, new Vector2(1f, 1f), new Vector2(-110f - i * 32f, -108f));
        }

        playerNameText = CreateFighterNameLabel("PlayerNameHUD", canvasRoot, new Vector2(0f, 1f), new Vector2(210f, -138f), TextAnchor.MiddleLeft);
        opponentNameText = CreateFighterNameLabel("OpponentNameHUD", canvasRoot, new Vector2(1f, 1f), new Vector2(-210f, -138f), TextAnchor.MiddleRight);

        // 3. Center Announcement Banner (ROUND 1 / FIGHT! / K.O.!)
        bannerObj = new GameObject("MatchBanner");
        bannerObj.transform.SetParent(canvasRoot, false);
        RectTransform bannerRt = bannerObj.AddComponent<RectTransform>();
        bannerRt.anchorMin = new Vector2(0f, 0.5f);
        bannerRt.anchorMax = new Vector2(1f, 0.5f);
        bannerRt.anchoredPosition = new Vector2(0f, 25f);
        bannerRt.sizeDelta = new Vector2(0f, 130f);

        Image bannerBg = bannerObj.AddComponent<Image>();
        bannerBg.color = new Color(0f, 0f, 0f, 0.55f);
        bannerBg.raycastTarget = false;

        GameObject bTxtObj = new GameObject("BannerText");
        bTxtObj.transform.SetParent(bannerObj.transform, false);
        RectTransform bTxtRt = bTxtObj.AddComponent<RectTransform>();
        bTxtRt.anchorMin = Vector2.zero;
        bTxtRt.anchorMax = Vector2.one;
        bTxtRt.sizeDelta = Vector2.zero;

        bannerText = bTxtObj.AddComponent<Text>();
        bannerText.font = uiFont;
        bannerText.fontSize = 74;
        bannerText.fontStyle = FontStyle.Italic;
        bannerText.alignment = TextAnchor.MiddleCenter;
        bannerText.raycastTarget = false;

        Outline bOutline = bTxtObj.AddComponent<Outline>();
        bOutline.effectColor = Color.black;
        bOutline.effectDistance = new Vector2(4f, -4f);

        bannerObj.SetActive(false);

        // 4. Combo Counter (Left side)
        GameObject comboObj = new GameObject("ComboText");
        comboObj.transform.SetParent(canvasRoot, false);
        RectTransform cRt = comboObj.AddComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0f, 0.5f);
        cRt.anchorMax = new Vector2(0f, 0.5f);
        cRt.anchoredPosition = new Vector2(170f, 60f);
        cRt.sizeDelta = new Vector2(280f, 70f);

        comboText = comboObj.AddComponent<Text>();
        comboText.font = uiFont;
        comboText.fontSize = 42;
        comboText.fontStyle = FontStyle.Italic;
        comboText.alignment = TextAnchor.MiddleLeft;
        comboText.color = new Color(1f, 0.72f, 0.1f);
        comboText.raycastTarget = false;

        Outline cOutline = comboObj.AddComponent<Outline>();
        cOutline.effectColor = Color.black;
        cOutline.effectDistance = new Vector2(3f, -3f);
        comboObj.SetActive(false);

        // 5. Guard Badge (Bottom-left above controls)
        guardBadgeObj = new GameObject("GuardBadge");
        guardBadgeObj.transform.SetParent(canvasRoot, false);
        RectTransform gRt = guardBadgeObj.AddComponent<RectTransform>();
        gRt.anchorMin = new Vector2(0f, 1f);
        gRt.anchorMax = new Vector2(0f, 1f);
        gRt.anchoredPosition = new Vector2(245f, -108f);
        gRt.sizeDelta = new Vector2(120f, 34f);

        Image gBg = guardBadgeObj.AddComponent<Image>();
        gBg.color = new Color(0.1f, 0.55f, 0.9f, 0.85f);
        gBg.raycastTarget = false;

        GameObject gTxtObj = new GameObject("GuardText");
        gTxtObj.transform.SetParent(guardBadgeObj.transform, false);
        RectTransform gTxtRt = gTxtObj.AddComponent<RectTransform>();
        gTxtRt.anchorMin = Vector2.zero;
        gTxtRt.anchorMax = Vector2.one;
        gTxtRt.sizeDelta = Vector2.zero;
        Text gTxt = gTxtObj.AddComponent<Text>();
        gTxt.font = uiFont;
        gTxt.fontSize = 20;
        gTxt.fontStyle = FontStyle.Italic;
        gTxt.alignment = TextAnchor.MiddleCenter;
        gTxt.color = Color.white;
        gTxt.text = "GUARD";
        gTxt.raycastTarget = false;

        guardBadgeObj.SetActive(false);

        // 6. Bottom Control Hint Bar
        GameObject hintBar = new GameObject("ControlHintBar");
        hintBar.transform.SetParent(canvasRoot, false);
        RectTransform hRt = hintBar.AddComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0.5f, 0f);
        hRt.anchorMax = new Vector2(0.5f, 0f);
        hRt.anchoredPosition = new Vector2(0f, 22f);
        bool is2P = PlayerPrefs.GetInt("GameMode", 0) == 1;
        hRt.sizeDelta = new Vector2(is2P ? 920f : 860f, 32f);

        Image hBg = hintBar.AddComponent<Image>();
        hBg.color = new Color(0f, 0f, 0f, 0.48f);
        hBg.raycastTarget = false;

        GameObject hTxtObj = new GameObject("HintText");
        hTxtObj.transform.SetParent(hintBar.transform, false);
        RectTransform htRt = hTxtObj.AddComponent<RectTransform>();
        htRt.anchorMin = Vector2.zero;
        htRt.anchorMax = Vector2.one;
        htRt.sizeDelta = Vector2.zero;
        Text hTxt = hTxtObj.AddComponent<Text>();
        hTxt.font = uiFont;
        hTxt.fontSize = 14;
        hTxt.alignment = TextAnchor.MiddleCenter;
        hTxt.color = new Color(1f, 1f, 1f, 0.85f);
        hTxt.text = is2P
            ? "P1: [WASD] + [1-4] + [R] FINISHER + [SPACE] GUARD   |   P2: [ARROWS] + [J/K/L/I] + [R-SHIFT] GUARD"
            : "[1-4] ATTACK   |   [R] FINISHER   |   [E] DODGE   |   [SPACE/SHIFT] GUARD   |   [ESC] PAUSE";
        hTxt.raycastTarget = false;

        // 7. Player Rage Bar (under PlayerNameHUD)
        GameObject rageBgObj = new GameObject("RageBar");
        rageBgObj.transform.SetParent(canvasRoot, false);
        RectTransform rbRt = rageBgObj.AddComponent<RectTransform>();
        rbRt.anchorMin = new Vector2(0f, 1f);
        rbRt.anchorMax = new Vector2(0f, 1f);
        rbRt.anchoredPosition = new Vector2(215f, -170f);
        rbRt.sizeDelta = new Vector2(270f, 20f);

        Image rbBg = rageBgObj.AddComponent<Image>();
        rbBg.color = new Color(0.08f, 0.08f, 0.12f, 0.88f);
        rbBg.raycastTarget = false;
        Outline rbOl = rageBgObj.AddComponent<Outline>();
        rbOl.effectColor = new Color(0.2f, 0.8f, 1f, 0.8f);
        rbOl.effectDistance = new Vector2(1.5f, -1.5f);

        GameObject rageFillObj = new GameObject("RageFill");
        rageFillObj.transform.SetParent(rageBgObj.transform, false);
        rageFillRect = rageFillObj.AddComponent<RectTransform>();
        rageFillRect.anchorMin = Vector2.zero;
        rageFillRect.anchorMax = new Vector2(0f, 1f);
        rageFillRect.sizeDelta = Vector2.zero;
        rageFillImg = rageFillObj.AddComponent<Image>();
        rageFillImg.color = new Color(0.15f, 0.78f, 1f, 0.95f);
        rageFillImg.raycastTarget = false;

        GameObject rlObj = new GameObject("RageLabel");
        rlObj.transform.SetParent(rageBgObj.transform, false);
        RectTransform rlRt = rlObj.AddComponent<RectTransform>();
        rlRt.anchorMin = Vector2.zero;
        rlRt.anchorMax = Vector2.one;
        rlRt.sizeDelta = Vector2.zero;
        rageLabelText = rlObj.AddComponent<Text>();
        rageLabelText.font = uiFont;
        rageLabelText.fontSize = 13;
        rageLabelText.fontStyle = FontStyle.Italic;
        rageLabelText.alignment = TextAnchor.MiddleCenter;
        rageLabelText.color = Color.white;
        rageLabelText.text = "RAGE  0%";
        rageLabelText.raycastTarget = false;
    }

    Image CreateRoundDot(string name, Transform parent, Vector2 anchor, Vector2 anchoredPos)
    {
        GameObject dot = new GameObject(name);
        dot.transform.SetParent(parent, false);
        RectTransform rt = dot.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(22f, 22f);

        Image img = dot.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);
        img.raycastTarget = false;

        Outline ol = dot.AddComponent<Outline>();
        ol.effectColor = Color.black;
        ol.effectDistance = new Vector2(2f, -2f);
        return img;
    }

    Text CreateFighterNameLabel(string name, Transform parent, Vector2 anchor, Vector2 anchoredPos, TextAnchor alignment)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(260f, 36f);

        Text txt = obj.AddComponent<Text>();
        txt.font = uiFont;
        txt.fontSize = 24;
        txt.fontStyle = FontStyle.Italic;
        txt.alignment = alignment;
        txt.color = Color.white;
        txt.raycastTarget = false;

        Outline ol = obj.AddComponent<Outline>();
        ol.effectColor = Color.black;
        ol.effectDistance = new Vector2(2f, -2f);
        return txt;
    }
}
