using System;
using UnityEngine;
using UnityEngine.UI;

namespace Shared.Dialogs
{

public sealed class MessageDialogView : MonoBehaviour, IDialogService
{
    [SerializeField]
    private GameObject root;

    [SerializeField]
    private Text messageLabel;

    [SerializeField]
    private Button closeButton;

    private Action onClosed;
    private bool listenersAttached;

    private void Awake()
    {
        AttachListeners();
        Hide();
    }

    private void OnDestroy()
    {
        DetachListeners();
    }

    public void Configure(GameObject root, Text messageLabel, Button closeButton)
    {
        DetachListeners();

        this.root = root;
        this.messageLabel = messageLabel;
        this.closeButton = closeButton;

        AttachListeners();
    }

    private void AttachListeners()
    {
        if (listenersAttached)
        {
            return;
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HandleCloseButtonClicked);
        }

        listenersAttached = true;
    }

    private void DetachListeners()
    {
        if (!listenersAttached)
        {
            return;
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(HandleCloseButtonClicked);
        }

        listenersAttached = false;
    }

    public void Show(string message, Action onClosedCallback)
    {
        if (messageLabel != null)
        {
            messageLabel.text = message ?? string.Empty;
        }

        onClosed = onClosedCallback;

        if (root != null)
        {
            root.SetActive(true);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    public void Hide()
    {
        if (root != null)
        {
            root.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }

        onClosed = null;
    }

    private void HandleCloseButtonClicked()
    {
        Action callback = onClosed;
        onClosed = null;

        if (root != null)
        {
            root.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }

        callback?.Invoke();
    }
}

}
