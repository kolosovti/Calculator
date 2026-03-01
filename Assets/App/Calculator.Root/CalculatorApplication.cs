using Calculator.Core.UseCases;
using Calculator.Infrastructure;
using Calculator.Presentation;
using Shared.Dialogs;
using UnityEngine;

namespace Calculator.Root
{

public sealed class CalculatorApplication : MonoBehaviour
{
    [SerializeField]
    private CalculatorView calculatorView;

    [SerializeField]
    private MessageDialogView dialogView;

    private CalculatorPresenter presenter;
    private bool isInitialized;

    private void Awake()
    {
        Initialize();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            presenter?.Persist();
        }
    }

    private void OnApplicationQuit()
    {
        presenter?.Persist();
    }

    private void OnDestroy()
    {
        presenter?.Dispose();
    }

    public void Configure(CalculatorView calculatorView, MessageDialogView dialogView)
    {
        this.calculatorView = calculatorView;
        this.dialogView = dialogView;
    }

    private void Reset()
    {
        calculatorView = GetComponentInChildren<CalculatorView>(true);
        dialogView = GetComponentInChildren<MessageDialogView>(true);
    }

    private void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        if (calculatorView == null || dialogView == null)
        {
            Debug.LogError("CalculatorApplication is not configured. Assign CalculatorView and MessageDialogView on the scene object.");
            enabled = false;
            return;
        }

        FileCalculatorStateStorage stateStorage = new FileCalculatorStateStorage();

        LoadCalculatorStateUseCase loadStateUseCase = new LoadCalculatorStateUseCase(stateStorage);
        UpdateInputDraftUseCase updateInputDraftUseCase = new UpdateInputDraftUseCase();
        SubmitExpressionUseCase submitExpressionUseCase = new SubmitExpressionUseCase();
        PersistCalculatorStateUseCase persistStateUseCase = new PersistCalculatorStateUseCase(stateStorage);

        presenter = new CalculatorPresenter(
            calculatorView,
            dialogView,
            loadStateUseCase,
            updateInputDraftUseCase,
            submitExpressionUseCase,
            persistStateUseCase);

        presenter.Initialize();
        isInitialized = true;
    }
}

}
