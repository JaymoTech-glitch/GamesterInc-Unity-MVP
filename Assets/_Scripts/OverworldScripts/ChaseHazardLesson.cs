using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChaseHazardLesson : MonoBehaviour
{
    private const string CompletionKey = "ChasePedestrianRouteCompleted";
    private const string IdentifyPrompt = "What could trip someone on this route? Select the hazard in the close-up.";
    private const string ChoicePrompt = "The pipe blocks the pedestrian route and could trip someone. What would you do?";
    private const string StepFeedback = "Stepping over the pipe could make you trip. It also leaves the route blocked for the next person.";
    private const string BypassFeedback = "Leaving the route could put you in the path of moving vehicles. Keep to designated routes.";
    private const string SuccessFeedback = "Lesson complete. You avoided the trip hazard and warned others. Report the blockage to your supervisor so the route can be made safe.";

    private static readonly Color PanelColor = new Color32(24, 38, 43, 255);
    private static readonly Color ButtonColor = new Color32(52, 86, 96, 255);
    private static readonly Color MarkingColor = new Color32(244, 202, 101, 255);

    [SerializeField] private DialogueManager dialogue;
    [SerializeField] private Sprite pipeSprite;
    [SerializeField] private Sprite chasePortrait;

    public static bool IsOpen => activeLesson != null;
    private static ChaseHazardLesson activeLesson;

    private RectTransform overlay;
    private Text prompt;
    private Text routeLabel;
    private Button hazard;
    private GameObject choices;
    private Button firstChoice;
    private Button action;

    private void Start()
    {
        if (PlayerPrefs.GetInt(CompletionKey) != 0)
            return;

        // The same pipe appears beside Chase and in the interactive close-up.
        var pipe = new GameObject("Pipe obstructing pedestrian route", typeof(SpriteRenderer));
        pipe.transform.position = transform.position + new Vector3(-2.1f, -0.2f, 0f);
        pipe.transform.localScale = Vector3.one * (1.55f / pipeSprite.bounds.size.x);
        pipe.transform.SetParent(transform, true);
        var renderer = pipe.GetComponent<SpriteRenderer>();
        renderer.sprite = pipeSprite;
        renderer.sortingLayerID = GetComponent<SpriteRenderer>().sortingLayerID;
        renderer.sortingOrder = 5;
    }

    public bool TryOpen()
    {
        if (PlayerPrefs.GetInt(CompletionKey) != 0)
            return false;

        if (overlay == null)
            CreateView();

        activeLesson = this;
        overlay.SetAsLastSibling();
        overlay.gameObject.SetActive(true);
        prompt.text = IdentifyPrompt;
        routeLabel.text = "Pedestrian route";
        choices.SetActive(false);
        action.gameObject.SetActive(false);
        hazard.interactable = true;
        hazard.Select();
        return true;
    }

    private void IdentifyHazard()
    {
        routeLabel.text = "Trip hazard identified";
        hazard.interactable = false;
        ShowChoices();
    }

    private void ShowChoices()
    {
        prompt.text = ChoicePrompt;
        action.gameObject.SetActive(false);
        choices.SetActive(true);
        firstChoice.Select();
    }

    private void ShowFeedback(string feedback, bool completed)
    {
        choices.SetActive(false);
        prompt.text = feedback;
        action.onClick.RemoveAllListeners();

        if (completed)
        {
            PlayerPrefs.SetInt(CompletionKey, 1);
            PlayerPrefs.Save();
            SetAction("Return to the overworld", Close);
        }
        else
        {
            SetAction("Try again", ShowChoices);
        }
    }

    private void SetAction(string label, UnityAction callback)
    {
        action.GetComponentInChildren<Text>(true).text = label;
        action.onClick.AddListener(callback);
        action.gameObject.SetActive(true);
        action.Select();
    }

    private void Close()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
        overlay.gameObject.SetActive(false);
        activeLesson = null;
    }

    private void OnDestroy()
    {
        if (activeLesson == this)
            activeLesson = null;
        if (overlay != null)
            Destroy(overlay.gameObject);
    }

    private void CreateView()
    {
        overlay = new GameObject("Chase's hazard lesson", typeof(RectTransform), typeof(Image))
            .GetComponent<RectTransform>();
        overlay.SetParent(dialogue.BackgroundBox.parent, false);
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = Vector2.zero;
        overlay.offsetMax = Vector2.zero;
        overlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.34f);
        var canvas = overlay.gameObject.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;
        overlay.gameObject.AddComponent<GraphicRaycaster>();

        var panel = Place(overlay, "Lesson panel", 0, 0, 1650, 650);
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0);
        panel.anchoredPosition = new Vector2(-825, 686);
        panel.gameObject.AddComponent<Image>().color = PanelColor;

        Picture(panel, "Chase portrait", chasePortrait, 34, 20, 105, 105);
        Label(panel, "Chase  /  Keep pedestrian routes clear", 40, 154, 18, 1450, 102, MarkingColor);

        var route = Place(panel, "Pedestrian route close-up", 40, 136, 430, 454);
        route.gameObject.AddComponent<Image>().color = new Color32(55, 70, 69, 255);
        Place(route, "Left route edge", 45, 28, 9, 330).gameObject.AddComponent<Image>().color = MarkingColor;
        Place(route, "Right route edge", 376, 28, 9, 330).gameObject.AddComponent<Image>().color = MarkingColor;
        hazard = MakeButton(route, "Pipe across the walkway", "", 73, 62, 284, 270, IdentifyHazard);
        Picture((RectTransform)hazard.transform, "Pipe", pipeSprite, 2, 0, 280, 256);
        routeLabel = Label(route, "", 32, 19, 367, 392, 62, Color.white);
        routeLabel.alignment = TextAnchor.MiddleCenter;

        prompt = Label(panel, "", 38, 515, 134, 1085, 205, Color.white);
        choices = Place(panel, "Responses", 515, 336, 1085, 278).gameObject;
        RectTransform responses = (RectTransform)choices.transform;
        firstChoice = MakeButton(responses, "Step over", "Step over the pipe and carry on", 0, 0, 1085, 75,
            () => ShowFeedback(StepFeedback, false));
        MakeButton(responses, "Stop and report", "Stop, warn others and report the blockage", 0, 91, 1085, 75,
            () => ShowFeedback(SuccessFeedback, true));
        MakeButton(responses, "Leave the route", "Go around it through the vehicle area", 0, 182, 1085, 75,
            () => ShowFeedback(BypassFeedback, false));

        action = MakeButton(panel, "Continue lesson", "", 515, 370, 750, 90, null);
    }

    // Positions are in the existing dialogue canvas's 1920 x 1080 design units.
    private static RectTransform Place(RectTransform parent, string name, float x, float y, float width, float height)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    private Text Label(RectTransform parent, string value, int fontSize, float x, float y, float width, float height, Color color)
    {
        var label = Place(parent, "Text", x, y, width, height).gameObject.AddComponent<Text>();
        label.font = dialogue.MessageText.font;
        label.fontSize = fontSize;
        label.text = value;
        label.color = color;
        label.alignment = TextAnchor.MiddleLeft;
        label.raycastTarget = false;
        return label;
    }

    private static void Picture(RectTransform parent, string name, Sprite sprite, float x, float y, float width, float height)
    {
        var image = Place(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private Button MakeButton(RectTransform parent, string name, string label, float x, float y, float width, float height,
        UnityAction callback)
    {
        RectTransform rect = Place(parent, name, x, y, width, height);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = ButtonColor;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Label(rect, label, 34, 24, 0, width - 48, height, Color.white);
        if (callback != null)
            button.onClick.AddListener(callback);
        return button;
    }
}
