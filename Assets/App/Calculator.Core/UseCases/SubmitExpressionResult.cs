using Calculator.Core.Domain;

namespace Calculator.Core.UseCases
{

public sealed class SubmitExpressionResult
{
    public SubmitExpressionResult(HistoryEntry historyEntry, bool hasError, string inputToRestore)
    {
        HistoryEntry = historyEntry;
        HasError = hasError;
        InputToRestore = inputToRestore ?? string.Empty;
    }

    public HistoryEntry HistoryEntry { get; }

    public bool HasError { get; }

    public string InputToRestore { get; }
}

}
