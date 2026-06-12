using UnityEngine;
using UnityEngine.UI;

public static class RuntimeBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        EnsureManager<GameManager>("_GameManager");
        EnsureManager<SceneController>("_SceneController");
        EnsureManager<SoundManager>("_SoundManager");

        if (Object.FindObjectOfType<HUDController>() == null || Object.FindObjectOfType<UIManager>() == null)
        {
            CreateHUDAndFeedback();
        }

        if (Object.FindObjectOfType<AutoLevelSpawner>() == null)
        {
            GameObject spawner = new GameObject("_AutoLevelSpawner");
            spawner.AddComponent<AutoLevelSpawner>();
        }
    }

    private static T EnsureManager<T>(string objectName) where T : Component
    {
        T existing = Object.FindObjectOfType<T>();
        if (existing != null)
        {
            return existing;
        }

        GameObject managerObject = new GameObject(objectName);
        return managerObject.AddComponent<T>();
    }

    private static void CreateHUDAndFeedback()
    {
        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject hudObject = new GameObject("HUD");
        hudObject.transform.SetParent(canvasObject.transform, false);
        HUDController hud = hudObject.AddComponent<HUDController>();

        Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        Text scoreText = CreateHudText("ScoreText", hudObject.transform, font, new Vector2(20f, -20f), "Score: 0");
        Text livesText = CreateHudText("LivesText", hudObject.transform, font, new Vector2(20f, -50f), "Lives: 3");
        Text itemsText = CreateHudText("ItemsText", hudObject.transform, font, new Vector2(20f, -80f), "Items: 0");
        Text levelText = CreateHudText("LevelText", hudObject.transform, font, new Vector2(20f, -110f), "Level: 1");
        Text statusText = CreateCenteredStatusText("StatusText", hudObject.transform, font);
        hud.Configure(scoreText, livesText, itemsText, levelText, statusText);

        GameObject feedbackObject = new GameObject("Feedback");
        feedbackObject.transform.SetParent(canvasObject.transform, false);
        UIManager uiManager = feedbackObject.AddComponent<UIManager>();

        CanvasGroup damage = CreateFullscreenPulse("DamageFlash", feedbackObject.transform, new Color(1f, 0.2f, 0.2f, 0.4f));
        CanvasGroup jump = CreateFullscreenPulse("JumpPulse", feedbackObject.transform, new Color(0.6f, 0.8f, 1f, 0.25f));
        CanvasGroup collect = CreateFullscreenPulse("CollectPulse", feedbackObject.transform, new Color(1f, 0.9f, 0.3f, 0.25f));
        uiManager.ConfigureFeedback(damage, jump, collect);
    }

    private static Text CreateHudText(string name, Transform parent, Font font, Vector2 anchoredPosition, string initialText)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        Text text = textObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = 24;
        text.alignment = TextAnchor.UpperLeft;
        text.color = Color.white;
        text.text = initialText;

        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(350f, 30f);

        return text;
    }

    private static CanvasGroup CreateFullscreenPulse(string name, Transform parent, Color color)
    {
        GameObject pulseObject = new GameObject(name);
        pulseObject.transform.SetParent(parent, false);

        Image image = pulseObject.AddComponent<Image>();
        image.color = color;

        RectTransform rect = pulseObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        CanvasGroup group = pulseObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        return group;
    }

    private static Text CreateCenteredStatusText(string name, Transform parent, Font font)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        Text text = textObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = 32;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.95f, 0.75f);
        text.text = string.Empty;

        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.85f);
        rect.anchorMax = new Vector2(0.5f, 0.85f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(900f, 80f);

        return text;
    }
}
