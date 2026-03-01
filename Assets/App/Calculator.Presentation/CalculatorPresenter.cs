using System;
using System.Collections.Generic;
using Calculator.Core.Domain;
using Calculator.Core.UseCases;
using Shared.Dialogs;

namespace Calculator.Presentation
{

public sealed class CalculatorPresenter : IDisposable
{
    private const string InvalidInputMessage = "Please check the expression you just entered";

    private readonly ICalculatorView view;
    private readonly IDialogService dialogService;
    private readonly LoadCalculatorStateUseCase loadStateUseCase;
    private readonly UpdateInputDraftUseCase updateInputDraftUseCase;
    private readonly SubmitExpressionUseCase submitExpressionUseCase;
    private readonly PersistCalculatorStateUseCase persistStateUseCase;

    private CalculatorState state;
    private bool isDisposed;

    public CalculatorPresenter(
        ICalculatorView view,
        IDialogService dialogService,
        LoadCalculatorStateUseCase loadStateUseCase,
        UpdateInputDraftUseCase updateInputDraftUseCase,
        SubmitExpressionUseCase submitExpressionUseCase,
        PersistCalculatorStateUseCase persistStateUseCase)
    {
        this.view = view;
        this.dialogService = dialogService;
        this.loadStateUseCase = loadStateUseCase;
        this.updateInputDraftUseCase = updateInputDraftUseCase;
        this.submitExpressionUseCase = submitExpressionUseCase;
        this.persistStateUseCase = persistStateUseCase;
    }

    public void Initialize()
    {
        state = loadStateUseCase.Execute();

        view.InputChanged += HandleInputChanged;
        view.ResultRequested += HandleResultRequested;

        view.SetInput(state.CurrentInput);
        RenderHistory();
    }

    public void Persist()
    {
        if (state == null)
        {
            return;
        }

        persistStateUseCase.Execute(state);
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;

        view.InputChanged -= HandleInputChanged;
        view.ResultRequested -= HandleResultRequested;

        Persist();
    }

    private void HandleInputChanged(string input)
    {
        if (state == null)
        {
            return;
        }

        updateInputDraftUseCase.Execute(state, input);
        persistStateUseCase.Execute(state);
    }

    private void HandleResultRequested()
    {
        if (state == null)
        {
            return;
        }

        updateInputDraftUseCase.Execute(state, view.GetInput());

        SubmitExpressionResult result = submitExpressionUseCase.Execute(state);

        if (result == null)
        {
            return;
        }

        view.SetInput(string.Empty);
        updateInputDraftUseCase.Execute(state, string.Empty);
        persistStateUseCase.Execute(state);
        RenderHistory();

        if (!result.HasError)
        {
            return;
        }

        dialogService.Show(InvalidInputMessage, () =>
        {
            view.SetInput(result.InputToRestore);
            updateInputDraftUseCase.Execute(state, result.InputToRestore);
            persistStateUseCase.Execute(state);
        });
    }

    private void RenderHistory()
    {
        if (state == null)
        {
            return;
        }

        List<string> historyLines = new List<string>();

        for (int i = state.History.Count - 1; i >= 0; i--)
        {
            HistoryEntry entry = state.History[i];

            if (entry.IsError)
            {
                historyLines.Add($"{entry.Expression}=ERROR");
            }
            else
            {
                historyLines.Add($"{entry.Expression}={entry.Output}");
            }
        }

        view.SetHistoryLines(historyLines);
    }
}

}
