using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class WorldMapGame : MonoBehaviour
{
    private readonly string[] eraNames = { "Before Colonization", "World War I", "World War II", "Modern World" };
    private readonly int[] eraYears = { 1444, 1914, 1936, 2026 };
    private readonly string[][] nationRosters =
    {
        new[]
        {
            "Mali Empire", "Songhai Empire", "Kingdom of Kongo", "Ethiopian Empire", "Ming China",
            "Ashikaga Shogunate", "Delhi Sultanate", "Vijayanagara Empire", "Khmer Empire", "Majapahit",
            "Ottoman Empire", "Mamluk Sultanate", "Kingdom of France", "Kingdom of England", "Castile",
            "Aztec Triple Alliance", "Inca Empire", "Haudenosaunee Confederacy"
        },
        new[]
        {
            "Austria-Hungary", "Belgium", "Bulgaria", "British Empire", "France", "German Empire",
            "Greece", "Italy", "Montenegro", "Netherlands", "Ottoman Empire", "Portugal", "Romania",
            "Russian Empire", "Serbia", "Spain", "Sweden", "United States", "Japan", "China",
            "Brazil", "Mexico", "Persia", "Ethiopia"
        },
        new[]
        {
            "Australia", "Belgium", "Brazil", "Canada", "China", "Finland", "France", "Germany",
            "Greece", "Hungary", "Italy", "Japan", "Mexico", "Netherlands", "New Zealand", "Norway",
            "Poland", "Romania", "Soviet Union", "Spain", "Sweden", "Turkey", "United Kingdom",
            "United States", "Yugoslavia"
        },
        new[]
        {
            "Argentina", "Australia", "Brazil", "Canada", "China", "Egypt", "France", "Germany",
            "India", "Indonesia", "Iran", "Israel", "Italy", "Japan", "Mexico", "Nigeria",
            "Pakistan", "Poland", "Russia", "Saudi Arabia", "South Africa", "South Korea", "Spain",
            "Turkey", "Ukraine", "United Kingdom", "United States", "Vietnam"
        }
    };

    private readonly Dictionary<string, Vector2> nationCoordinates = new Dictionary<string, Vector2>
    {
        { "Mali Empire", new Vector2(-4f, 17f) },
        { "Songhai Empire", new Vector2(1f, 16f) },
        { "Kingdom of Kongo", new Vector2(15f, -5f) },
        { "Ethiopian Empire", new Vector2(39f, 9f) },
        { "Ming China", new Vector2(105f, 35f) },
        { "Ashikaga Shogunate", new Vector2(139f, 36f) },
        { "Delhi Sultanate", new Vector2(77f, 28f) },
        { "Vijayanagara Empire", new Vector2(76f, 15f) },
        { "Khmer Empire", new Vector2(104f, 13f) },
        { "Majapahit", new Vector2(111f, -7f) },
        { "Ottoman Empire", new Vector2(29f, 41f) },
        { "Mamluk Sultanate", new Vector2(31f, 27f) },
        { "Kingdom of France", new Vector2(2f, 47f) },
        { "Kingdom of England", new Vector2(-2f, 53f) },
        { "Castile", new Vector2(-4f, 40f) },
        { "Aztec Triple Alliance", new Vector2(-99f, 19f) },
        { "Inca Empire", new Vector2(-75f, -9f) },
        { "Haudenosaunee Confederacy", new Vector2(-75f, 44f) },
        { "Austria-Hungary", new Vector2(16f, 48f) },
        { "Belgium", new Vector2(4.5f, 50.5f) },
        { "Bulgaria", new Vector2(25f, 42f) },
        { "British Empire", new Vector2(-2f, 54f) },
        { "France", new Vector2(2f, 46f) },
        { "German Empire", new Vector2(10f, 51f) },
        { "Greece", new Vector2(22f, 39f) },
        { "Italy", new Vector2(12f, 42.5f) },
        { "Montenegro", new Vector2(19f, 42f) },
        { "Netherlands", new Vector2(5f, 52f) },
        { "Portugal", new Vector2(-8f, 39f) },
        { "Romania", new Vector2(25f, 46f) },
        { "Russian Empire", new Vector2(37f, 55f) },
        { "Serbia", new Vector2(21f, 44f) },
        { "Spain", new Vector2(-4f, 40f) },
        { "Sweden", new Vector2(16f, 62f) },
        { "United States", new Vector2(-98f, 39f) },
        { "Japan", new Vector2(138f, 36f) },
        { "China", new Vector2(103f, 35f) },
        { "Brazil", new Vector2(-52f, -10f) },
        { "Mexico", new Vector2(-102f, 23f) },
        { "Persia", new Vector2(53f, 32f) },
        { "Ethiopia", new Vector2(40f, 9f) },
        { "Australia", new Vector2(134f, -25f) },
        { "Canada", new Vector2(-106f, 56f) },
        { "Finland", new Vector2(26f, 64f) },
        { "Germany", new Vector2(10f, 51f) },
        { "Hungary", new Vector2(19f, 47f) },
        { "New Zealand", new Vector2(174f, -41f) },
        { "Norway", new Vector2(8f, 61f) },
        { "Poland", new Vector2(19f, 52f) },
        { "Soviet Union", new Vector2(60f, 58f) },
        { "Turkey", new Vector2(35f, 39f) },
        { "United Kingdom", new Vector2(-2f, 54f) },
        { "Yugoslavia", new Vector2(20f, 44f) },
        { "Argentina", new Vector2(-64f, -34f) },
        { "Egypt", new Vector2(30f, 27f) },
        { "India", new Vector2(79f, 22f) },
        { "Indonesia", new Vector2(118f, -2f) },
        { "Iran", new Vector2(53f, 32f) },
        { "Israel", new Vector2(35f, 31f) },
        { "Nigeria", new Vector2(8f, 9f) },
        { "Pakistan", new Vector2(69f, 30f) },
        { "Russia", new Vector2(100f, 61f) },
        { "Saudi Arabia", new Vector2(45f, 24f) },
        { "South Africa", new Vector2(24f, -29f) },
        { "South Korea", new Vector2(127f, 36f) },
        { "Ukraine", new Vector2(32f, 49f) },
        { "Vietnam", new Vector2(108f, 16f) }
    };

    private static Sprite whiteSprite;
    private static Sprite markerSprite;

    private Canvas canvas;
    private RectTransform mapRect;
    private RectTransform markerRect;
    private MapPanZoom mapPanZoom;
    private Text eraText;
    private Text nationText;
    private Text dateText;
    private Text clockStateText;
    private Text eventText;
    private Text detailNationText;
    private Text detailEraText;
    private Text detailDateText;
    private Button pauseButton;
    private readonly List<Button> speedButtons = new List<Button>();
    private DateTime campaignDate = new DateTime(1936, 1, 1);
    private float dayAccumulator;
    private int eraIndex = 2;
    private int nationIndex = 7;
    private int speed = 1;
    private bool paused = true;
    private string latestEvent = "Campaign ready. Choose a nation and begin.";

    private string SelectedNation
    {
        get { return nationRosters[eraIndex][nationIndex]; }
    }

    private void Start()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Texture2D mapTexture = Resources.Load<Texture2D>("WorldMap");
        if (mapTexture == null)
        {
            Debug.LogError("WorldMap.png could not be loaded from Assets/Resources.");
            return;
        }

        EnsureEventSystem();
        BuildScreen(mapTexture);
        RefreshScreen();
    }

    private void Update()
    {
        if (paused) return;
        dayAccumulator += Time.unscaledDeltaTime * speed;
        bool advanced = false;
        while (dayAccumulator >= 1f)
        {
            dayAccumulator -= 1f;
            AdvanceDate(false);
            advanced = true;
        }
        if (advanced) RefreshClock();
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private void BuildScreen(Texture2D mapTexture)
    {
        GameObject canvasObject = new GameObject(
            "Full-Screen Map Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform viewport = CreatePanel(
            canvas.transform,
            "Map Viewport",
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero,
            Vector2.zero,
            Color.clear);
        viewport.gameObject.AddComponent<RectMask2D>();
        Image viewportImage = viewport.GetComponent<Image>();
        viewportImage.raycastTarget = true;

        GameObject mapObject = new GameObject("World Map Image", typeof(RectTransform), typeof(RawImage));
        mapRect = mapObject.GetComponent<RectTransform>();
        mapRect.SetParent(viewport, false);
        mapRect.anchorMin = Vector2.zero;
        mapRect.anchorMax = Vector2.one;
        mapRect.offsetMin = Vector2.zero;
        mapRect.offsetMax = Vector2.zero;
        RawImage rawMap = mapObject.GetComponent<RawImage>();
        rawMap.texture = mapTexture;
        rawMap.raycastTarget = false;

        mapPanZoom = viewport.gameObject.AddComponent<MapPanZoom>();
        mapPanZoom.Configure(mapRect, viewport, canvas);
        CreatePlayerMarker();

        CreatePanel(
            canvas.transform,
            "Top Bar",
            new Vector2(0f, 1f),
            new Vector2(1f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -88f),
            new Vector2(0f, 0f),
            new Color(0.045f, 0.075f, 0.09f, 0.94f));
        AddText(canvas.transform, "Game Title", "CONQUER", new Vector2(0.025f, 1f), new Vector2(0.23f, 1f),
            new Vector2(0f, -77f), new Vector2(0f, -8f), 26, TextAnchor.MiddleLeft, new Color(0.93f, 0.79f, 0.53f), FontStyle.Bold);
        AddText(canvas.transform, "Map Subtitle", "WORLD CAMPAIGN MAP", new Vector2(0.235f, 1f), new Vector2(0.48f, 1f),
            new Vector2(0f, -72f), new Vector2(0f, -11f), 12, TextAnchor.MiddleLeft, new Color(0.65f, 0.73f, 0.73f), FontStyle.Normal);

        RectTransform leftPanel = CreatePanel(canvas.transform, "Command Panel", new Vector2(0.02f, 0.17f), new Vector2(0.245f, 0.88f),
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 0f), new Color(0.045f, 0.07f, 0.085f, 0.93f));
        AddText(leftPanel, "Command Header", "COMMAND", new Vector2(0.08f, 0.86f), new Vector2(0.92f, 0.97f),
            Vector2.zero, Vector2.zero, 18, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
        AddText(leftPanel, "Era Caption", "CAMPAIGN ERA", new Vector2(0.08f, 0.76f), new Vector2(0.92f, 0.84f),
            Vector2.zero, Vector2.zero, 10, TextAnchor.MiddleLeft, new Color(0.72f, 0.78f, 0.76f), FontStyle.Bold);
        eraText = AddText(leftPanel, "Era Value", "", new Vector2(0.23f, 0.65f), new Vector2(0.77f, 0.75f),
            Vector2.zero, Vector2.zero, 14, TextAnchor.MiddleCenter, new Color(0.94f, 0.81f, 0.59f), FontStyle.Bold);
        CreateButton(leftPanel, "‹", new Vector2(0.08f, 0.65f), new Vector2(0.21f, 0.75f), () => ChangeEra(-1));
        CreateButton(leftPanel, "›", new Vector2(0.79f, 0.65f), new Vector2(0.92f, 0.75f), () => ChangeEra(1));
        AddText(leftPanel, "Nation Caption", "PLAYABLE NATION", new Vector2(0.08f, 0.51f), new Vector2(0.92f, 0.60f),
            Vector2.zero, Vector2.zero, 10, TextAnchor.MiddleLeft, new Color(0.72f, 0.78f, 0.76f), FontStyle.Bold);
        nationText = AddText(leftPanel, "Nation Value", "", new Vector2(0.20f, 0.35f), new Vector2(0.80f, 0.49f),
            Vector2.zero, Vector2.zero, 20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
        CreateButton(leftPanel, "‹", new Vector2(0.08f, 0.36f), new Vector2(0.19f, 0.48f), () => ChangeNation(-1));
        CreateButton(leftPanel, "›", new Vector2(0.81f, 0.36f), new Vector2(0.92f, 0.48f), () => ChangeNation(1));
        AddText(leftPanel, "Command Hint", "Choose a campaign era and nation. Drag the map to pan; use the mouse wheel to zoom.",
            new Vector2(0.08f, 0.09f), new Vector2(0.92f, 0.29f), Vector2.zero, Vector2.zero, 11,
            TextAnchor.MiddleLeft, new Color(0.66f, 0.73f, 0.73f), FontStyle.Normal);

        RectTransform rightPanel = CreatePanel(canvas.transform, "Intelligence Panel", new Vector2(0.755f, 0.17f), new Vector2(0.98f, 0.88f),
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.045f, 0.07f, 0.085f, 0.93f));
        AddText(rightPanel, "Intel Header", "COUNTRY INTELLIGENCE", new Vector2(0.08f, 0.86f), new Vector2(0.92f, 0.97f),
            Vector2.zero, Vector2.zero, 15, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
        AddText(rightPanel, "Your Nation Label", "YOUR NATION", new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.82f),
            Vector2.zero, Vector2.zero, 10, TextAnchor.MiddleLeft, new Color(0.84f, 0.70f, 0.45f), FontStyle.Bold);
        detailNationText = AddText(rightPanel, "Intel Nation", "", new Vector2(0.08f, 0.60f), new Vector2(0.92f, 0.73f),
            Vector2.zero, Vector2.zero, 21, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
        AddText(rightPanel, "Situation Label", "CAMPAIGN START", new Vector2(0.08f, 0.46f), new Vector2(0.92f, 0.54f),
            Vector2.zero, Vector2.zero, 10, TextAnchor.MiddleLeft, new Color(0.72f, 0.78f, 0.76f), FontStyle.Bold);
        detailEraText = AddText(rightPanel, "Intel Era", "", new Vector2(0.08f, 0.36f), new Vector2(0.92f, 0.45f),
            Vector2.zero, Vector2.zero, 13, TextAnchor.MiddleLeft, new Color(0.94f, 0.81f, 0.59f), FontStyle.Normal);
        detailDateText = AddText(rightPanel, "Intel Date", "", new Vector2(0.08f, 0.27f), new Vector2(0.92f, 0.35f),
            Vector2.zero, Vector2.zero, 12, TextAnchor.MiddleLeft, new Color(0.81f, 0.86f, 0.83f), FontStyle.Normal);
        eventText = AddText(rightPanel, "Campaign Event", "", new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.22f),
            Vector2.zero, Vector2.zero, 11, TextAnchor.LowerLeft, new Color(0.68f, 0.75f, 0.74f), FontStyle.Normal);

        RectTransform timePanel = CreatePanel(canvas.transform, "Time Controls", new Vector2(0.255f, 0.025f), new Vector2(0.745f, 0.14f),
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.045f, 0.07f, 0.085f, 0.95f));
        clockStateText = AddText(timePanel, "Clock State", "PAUSED", new Vector2(0.025f, 0.57f), new Vector2(0.16f, 0.92f),
            Vector2.zero, Vector2.zero, 10, TextAnchor.MiddleLeft, new Color(0.84f, 0.70f, 0.45f), FontStyle.Bold);
        dateText = AddText(timePanel, "Campaign Date", "", new Vector2(0.025f, 0.10f), new Vector2(0.25f, 0.61f),
            Vector2.zero, Vector2.zero, 18, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
        pauseButton = CreateButton(timePanel, "Resume", new Vector2(0.30f, 0.19f), new Vector2(0.43f, 0.81f), TogglePause);
        int[] speeds = { 1, 3, 5 };
        for (int i = 0; i < speeds.Length; i++)
        {
            int buttonSpeed = speeds[i];
            float left = 0.46f + i * 0.075f;
            speedButtons.Add(CreateButton(timePanel, buttonSpeed + "x", new Vector2(left, 0.19f),
                new Vector2(left + 0.065f, 0.81f), () => SetSpeed(buttonSpeed)));
        }
        CreateButton(timePanel, "Advance Day", new Vector2(0.70f, 0.19f), new Vector2(0.87f, 0.81f), AdvanceOneDay);
        CreateButton(timePanel, "Reset Map", new Vector2(0.89f, 0.19f), new Vector2(0.98f, 0.81f), () => mapPanZoom.ResetView());
    }

    private void CreatePlayerMarker()
    {
        GameObject markerObject = new GameObject("Player Nation Marker", typeof(RectTransform), typeof(Image));
        markerRect = markerObject.GetComponent<RectTransform>();
        markerRect.SetParent(mapRect, false);
        markerRect.sizeDelta = new Vector2(18f, 18f);
        Image marker = markerObject.GetComponent<Image>();
        marker.sprite = GetMarkerSprite();
        marker.color = new Color(1f, 0.78f, 0.36f, 1f);
        marker.raycastTarget = false;
    }

    private RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 offsetMin, Vector2 offsetMax, Color color)
    {
        GameObject panelObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        RectTransform rect = panelObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        Image image = panelObject.GetComponent<Image>();
        image.sprite = GetWhiteSprite();
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    private Text AddText(Transform parent, string name, string value, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax, int fontSize, TextAnchor alignment, Color color, FontStyle style)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.fontStyle = style;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private Button CreateButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax, Action action)
    {
        GameObject buttonObject = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = GetWhiteSprite();
        image.color = new Color(0.12f, 0.18f, 0.21f, 0.98f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.91f, 0.72f, 1f);
        colors.pressedColor = new Color(0.82f, 0.68f, 0.43f, 1f);
        colors.selectedColor = Color.white;
        button.colors = colors;
        button.onClick.AddListener(() => action());
        AddText(buttonObject.transform, "Label", label, Vector2.zero, Vector2.one,
            new Vector2(3f, 2f), new Vector2(-3f, -2f), 12, TextAnchor.MiddleCenter,
            new Color(0.92f, 0.91f, 0.86f), FontStyle.Bold);
        return button;
    }

    private void ChangeEra(int direction)
    {
        eraIndex = (eraIndex + direction + eraNames.Length) % eraNames.Length;
        nationIndex = 0;
        if (eraIndex == 2) nationIndex = 7;
        campaignDate = new DateTime(eraYears[eraIndex], 1, 1);
        latestEvent = "Campaign era changed. Time is paused.";
        paused = true;
        dayAccumulator = 0f;
        RefreshScreen();
    }

    private void ChangeNation(int direction)
    {
        nationIndex = (nationIndex + direction + nationRosters[eraIndex].Length) % nationRosters[eraIndex].Length;
        RefreshScreen();
    }

    private void TogglePause()
    {
        paused = !paused;
        dayAccumulator = 0f;
        RefreshClock();
    }

    private void SetSpeed(int value)
    {
        speed = value;
        RefreshClock();
    }

    private void AdvanceOneDay()
    {
        AdvanceDate(true);
        RefreshScreen();
    }

    private void AdvanceDate(bool manual)
    {
        DateTime previous = campaignDate;
        campaignDate = campaignDate.AddDays(1);
        if (campaignDate.Year != previous.Year)
        {
            latestEvent = "A new year begins.";
        }
        else if (campaignDate.Month != previous.Month)
        {
            latestEvent = "A new month begins.";
        }
        else if (manual)
        {
            latestEvent = "One day passes.";
        }
    }

    private void RefreshScreen()
    {
        eraText.text = eraYears[eraIndex] + " · " + eraNames[eraIndex];
        nationText.text = SelectedNation;
        detailNationText.text = SelectedNation;
        detailEraText.text = eraNames[eraIndex] + " · " + eraYears[eraIndex];
        detailDateText.text = "Starting " + new DateTime(eraYears[eraIndex], 1, 1).ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);
        eventText.text = latestEvent;
        UpdateMarker();
        RefreshClock();
    }

    private void RefreshClock()
    {
        if (dateText == null) return;
        dateText.text = campaignDate.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);
        clockStateText.text = paused ? "PAUSED" : "RUNNING · " + speed + "x";
        Text pauseLabel = pauseButton.GetComponentInChildren<Text>();
        pauseLabel.text = paused ? "Resume" : "Pause";
        for (int i = 0; i < speedButtons.Count; i++)
        {
            int buttonSpeed = new[] { 1, 3, 5 }[i];
            ColorBlock colors = speedButtons[i].colors;
            Color selected = new Color(0.78f, 0.61f, 0.33f, 1f);
            Color normal = Color.white;
            colors.normalColor = speed == buttonSpeed ? selected : normal;
            colors.highlightedColor = speed == buttonSpeed ? selected : new Color(1f, 0.91f, 0.72f, 1f);
            colors.pressedColor = new Color(0.82f, 0.68f, 0.43f, 1f);
            speedButtons[i].colors = colors;
        }
        eventText.text = latestEvent;
    }

    private void UpdateMarker()
    {
        if (markerRect == null) return;
        Vector2 position;
        if (!nationCoordinates.TryGetValue(SelectedNation, out position))
        {
            position = Vector2.zero;
        }
        markerRect.anchorMin = new Vector2((position.x + 180f) / 360f, 0.5f + position.y / 180f * 0.84f);
        markerRect.anchorMax = markerRect.anchorMin;
        markerRect.anchoredPosition = Vector2.zero;
    }

    private static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
        whiteSprite.hideFlags = HideFlags.HideAndDontSave;
        return whiteSprite;
    }

    private static Sprite GetMarkerSprite()
    {
        if (markerSprite != null) return markerSprite;
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                pixels[y * size + x] = distance <= 13f && distance >= 7f ? Color.white : Color.clear;
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        markerSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        markerSprite.hideFlags = HideFlags.HideAndDontSave;
        return markerSprite;
    }
}
