using System;
using Calculator.Presentation;
using Shared.Dialogs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Calculator.Root
{

public static class CalculatorUiFactory
{
    private static readonly Color BackgroundColor = Color.black;
    private static readonly Color CardColor = new Color(0.94f, 0.94f, 0.94f, 1f);
    private static readonly Color AccentColor = new Color(0.33f, 0.67f, 0.91f, 1f);
    private static readonly Color PlaceholderColor = new Color(0.67f, 0.67f, 0.67f, 1f);
    private static readonly Color TitleColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    public static CalculatorUiReferences CreateUiHierarchy()
    {
        CreateEventSystem();

        Canvas canvas = CreateCanvas();
        Font font = GetDefaultFont();
        RectTransform screenRoot = CreateScreenRoot(canvas.transform);

        CalculatorView calculatorView = CreateCalculatorView(screenRoot, font);
        MessageDialogView dialogView = CreateDialogView(screenRoot, font);

        return new CalculatorUiReferences(calculatorView, dialogView);
    }

    public static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler canvasScaler = canvasObject.GetComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1080f, 1920f);
        canvasScaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    public static EventSystem CreateEventSystem()
    {
        GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
        Type inputSystemModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");

        if (inputSystemModuleType != null)
        {
            eventSystemObject.AddComponent(inputSystemModuleType);
        }
        else
        {
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        return eventSystemObject.GetComponent<EventSystem>();
    }

    public static Font GetDefaultFont()
    {
        try
        {
            Font legacyRuntimeFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (legacyRuntimeFont != null)
            {
                return legacyRuntimeFont;
            }
        }
        catch
        {
        }

        try
        {
            Font arialFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (arialFont != null)
            {
                return arialFont;
            }
        }
        catch
        {
        }

        return Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "Verdana" }, 32);
    }

    private static RectTransform CreateScreenRoot(Transform parent)
    {
        GameObject screenObject = CreatePanel("CalculatorScreen", parent, BackgroundColor);
        RectTransform screenRect = screenObject.GetComponent<RectTransform>();
        StretchToParent(screenRect);

        return screenRect;
    }

    private static CalculatorView CreateCalculatorView(Transform parent, Font font)
    {
        GameObject card = CreatePanel("CalculatorCard", parent, CardColor);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        SetAnchors(cardRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        cardRect.sizeDelta = new Vector2(560f, 360f);
        cardRect.anchoredPosition = Vector2.zero;

        Text title = CreateText(
            "Title",
            card.transform,
            font,
            "CALCULATOR PRO ©",
            28,
            TextAnchor.MiddleCenter,
            TitleColor);
        title.fontStyle = FontStyle.Bold;

        SetAnchors(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        title.rectTransform.offsetMin = new Vector2(24f, -54f);
        title.rectTransform.offsetMax = new Vector2(-24f, -18f);

        InputField inputField = CreateInputField(card.transform, font);
        RectTransform inputRect = inputField.GetComponent<RectTransform>();
        SetAnchors(inputRect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        inputRect.offsetMin = new Vector2(36f, -108f);
        inputRect.offsetMax = new Vector2(-36f, -64f);

        GameObject lineObject = CreatePanel("Underline", card.transform, AccentColor);
        RectTransform lineRect = lineObject.GetComponent<RectTransform>();
        SetAnchors(lineRect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        lineRect.offsetMin = new Vector2(36f, -116f);
        lineRect.offsetMax = new Vector2(-36f, -112f);

        Text historyText = CreateHistoryTextArea(card.transform, font);
        RectTransform historyRect = historyText.transform.parent as RectTransform;
        SetAnchors(historyRect, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        historyRect.offsetMin = new Vector2(36f, 92f);
        historyRect.offsetMax = new Vector2(-36f, -122f);

        Button resultButton = CreateButton("ResultButton", card.transform, font, "RESULT", AccentColor);
        RectTransform resultRect = resultButton.GetComponent<RectTransform>();
        SetAnchors(resultRect, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f));
        resultRect.offsetMin = new Vector2(36f, 24f);
        resultRect.offsetMax = new Vector2(-36f, 74f);

        CalculatorView calculatorView = card.AddComponent<CalculatorView>();
        calculatorView.Configure(inputField, resultButton, historyText, null);

        return calculatorView;
    }

    private static MessageDialogView CreateDialogView(Transform parent, Font font)
    {
        GameObject overlay = CreatePanel("ErrorDialog", parent, new Color(0f, 0f, 0f, 0.01f));
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        StretchToParent(overlayRect);

        GameObject window = CreatePanel("Window", overlay.transform, CardColor);
        RectTransform windowRect = window.GetComponent<RectTransform>();
        SetAnchors(windowRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        windowRect.sizeDelta = new Vector2(560f, 280f);
        windowRect.anchoredPosition = Vector2.zero;

        Text messageText = CreateText(
            "Message",
            window.transform,
            font,
            "Please check the expression\nyou just entered",
            46,
            TextAnchor.MiddleCenter,
            new Color(0.14f, 0.14f, 0.14f, 1f));
        messageText.fontStyle = FontStyle.Bold;

        SetAnchors(messageText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        messageText.rectTransform.offsetMin = new Vector2(24f, 112f);
        messageText.rectTransform.offsetMax = new Vector2(-24f, -38f);

        Button closeButton = CreateButton("GotItButton", window.transform, font, "GOT IT", AccentColor);
        RectTransform closeButtonRect = closeButton.GetComponent<RectTransform>();
        SetAnchors(closeButtonRect, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f));
        closeButtonRect.offsetMin = new Vector2(36f, 28f);
        closeButtonRect.offsetMax = new Vector2(-36f, 78f);

        MessageDialogView dialogView = overlay.AddComponent<MessageDialogView>();
        dialogView.Configure(overlay, messageText, closeButton);

        return dialogView;
    }

    private static InputField CreateInputField(Transform parent, Font font)
    {
        GameObject inputObject = new GameObject("ExpressionInput", typeof(RectTransform), typeof(Image), typeof(InputField));
        inputObject.transform.SetParent(parent, false);

        Image image = inputObject.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.001f);

        InputField inputField = inputObject.GetComponent<InputField>();
        inputField.characterLimit = 100;
        inputField.lineType = InputField.LineType.SingleLine;
        inputField.contentType = InputField.ContentType.Standard;
        inputField.text = string.Empty;

        Text placeholder = CreateText(
            "Placeholder",
            inputObject.transform,
            font,
            "Enter an equation...",
            34,
            TextAnchor.MiddleLeft,
            PlaceholderColor);
        placeholder.fontStyle = FontStyle.Italic;

        Text valueText = CreateText(
            "Text",
            inputObject.transform,
            font,
            string.Empty,
            36,
            TextAnchor.MiddleLeft,
            new Color(0.23f, 0.23f, 0.23f, 1f));

        SetAnchors(placeholder.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        placeholder.rectTransform.offsetMin = Vector2.zero;
        placeholder.rectTransform.offsetMax = Vector2.zero;

        SetAnchors(valueText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        valueText.rectTransform.offsetMin = Vector2.zero;
        valueText.rectTransform.offsetMax = Vector2.zero;

        inputField.placeholder = placeholder;
        inputField.textComponent = valueText;

        return inputField;
    }

    private static Button CreateButton(string name, Transform parent, Font font, string label, Color color)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = color;

        Button button = buttonObject.GetComponent<Button>();

        Text labelText = CreateText(
            "Label",
            buttonObject.transform,
            font,
            label,
            38,
            TextAnchor.MiddleCenter,
            Color.white);
        labelText.fontStyle = FontStyle.Bold;

        SetAnchors(labelText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f));
        labelText.rectTransform.offsetMin = Vector2.zero;
        labelText.rectTransform.offsetMax = Vector2.zero;

        return button;
    }

    private static Text CreateHistoryTextArea(Transform parent, Font font)
    {
        GameObject historyArea = new GameObject("HistoryArea", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        historyArea.transform.SetParent(parent, false);

        Image background = historyArea.GetComponent<Image>();
        background.color = new Color(1f, 1f, 1f, 0.001f);

        GameObject historyTextObject = new GameObject("HistoryText", typeof(RectTransform), typeof(Text));
        historyTextObject.transform.SetParent(historyArea.transform, false);

        Text historyText = historyTextObject.GetComponent<Text>();
        historyText.font = font;
        historyText.text = string.Empty;
        historyText.fontSize = 22;
        historyText.alignment = TextAnchor.UpperRight;
        historyText.color = AccentColor;
        historyText.horizontalOverflow = HorizontalWrapMode.Overflow;
        historyText.verticalOverflow = VerticalWrapMode.Overflow;
        historyText.raycastTarget = false;
        historyText.supportRichText = false;

        RectTransform historyTextRect = historyText.rectTransform;
        SetAnchors(historyTextRect, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(1f, 1f));
        historyTextRect.offsetMin = new Vector2(0f, 0f);
        historyTextRect.offsetMax = new Vector2(-12f, 0f);

        GameObject scrollbarStub = new GameObject("ScrollbarStub", typeof(RectTransform), typeof(Image));
        scrollbarStub.transform.SetParent(historyArea.transform, false);

        Image scrollbarImage = scrollbarStub.GetComponent<Image>();
        scrollbarImage.color = new Color(0.72f, 0.87f, 0.97f, 0.8f);

        RectTransform scrollbarRect = scrollbarStub.GetComponent<RectTransform>();
        SetAnchors(scrollbarRect, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f));
        scrollbarRect.sizeDelta = new Vector2(6f, 0f);
        scrollbarRect.anchoredPosition = Vector2.zero;

        return historyText;
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject panelObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(parent, false);

        Image image = panelObject.GetComponent<Image>();
        image.color = color;

        return panelObject;
    }

    private static Text CreateText(
        string name,
        Transform parent,
        Font font,
        string content,
        int fontSize,
        TextAnchor alignment,
        Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.supportRichText = false;
        text.raycastTarget = false;

        return text;
    }

    private static void StretchToParent(RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private static void SetAnchors(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
    {
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.pivot = pivot;
    }
}

}
