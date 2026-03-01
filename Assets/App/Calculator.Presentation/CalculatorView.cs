using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Calculator.Presentation
{

public sealed class CalculatorView : MonoBehaviour, ICalculatorView
{
    [SerializeField]
    private InputField expressionInputField;

    [SerializeField]
    private Button resultButton;

    [SerializeField]
    private Text historyText;

    [SerializeField]
    private ScrollRect historyScrollRect;

    private bool suppressInputNotification;
    private bool listenersAttached;

    public event Action<string> InputChanged;

    public event Action ResultRequested;

    private void Awake()
    {
        AttachListeners();
    }

    private void OnDestroy()
    {
        DetachListeners();
    }

    public void Configure(
        InputField expressionInputField,
        Button resultButton,
        Text historyText,
        ScrollRect historyScrollRect)
    {
        DetachListeners();

        this.expressionInputField = expressionInputField;
        this.resultButton = resultButton;
        this.historyText = historyText;
        this.historyScrollRect = historyScrollRect;

        AttachListeners();
    }

    private void AttachListeners()
    {
        if (listenersAttached)
        {
            return;
        }

        if (expressionInputField != null)
        {
            expressionInputField.onValueChanged.AddListener(HandleInputChanged);
        }

        if (resultButton != null)
        {
            resultButton.onClick.AddListener(HandleResultButtonClicked);
        }

        listenersAttached = true;
    }

    private void DetachListeners()
    {
        if (!listenersAttached)
        {
            return;
        }

        if (expressionInputField != null)
        {
            expressionInputField.onValueChanged.RemoveListener(HandleInputChanged);
        }

        if (resultButton != null)
        {
            resultButton.onClick.RemoveListener(HandleResultButtonClicked);
        }

        listenersAttached = false;
    }

    public string GetInput()
    {
        return expressionInputField != null ? expressionInputField.text : string.Empty;
    }

    public void SetInput(string value)
    {
        if (expressionInputField == null)
        {
            return;
        }

        suppressInputNotification = true;
        expressionInputField.text = value ?? string.Empty;
        suppressInputNotification = false;
    }

    public void SetHistoryLines(IReadOnlyList<string> lines)
    {
        if (historyText == null)
        {
            return;
        }

        historyText.text = lines == null ? string.Empty : string.Join(Environment.NewLine, lines);

        Canvas.ForceUpdateCanvases();
        FitHistoryContentToText();

        if (historyScrollRect != null)
        {
            historyScrollRect.verticalNormalizedPosition = 1f;
        }
    }

    private void HandleInputChanged(string value)
    {
        if (suppressInputNotification)
        {
            return;
        }

        InputChanged?.Invoke(value);
    }

    private void HandleResultButtonClicked()
    {
        ResultRequested?.Invoke();
    }

    private void FitHistoryContentToText()
    {
        RectTransform historyTextRect = historyText.rectTransform;
        RectTransform historyContentRect = historyTextRect.parent as RectTransform;

        if (historyScrollRect == null || historyContentRect == null || historyScrollRect.viewport == null)
        {
            return;
        }

        float preferredHeight = Mathf.Max(historyText.preferredHeight, historyScrollRect.viewport.rect.height);

        historyTextRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
        historyContentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
    }
}

}
