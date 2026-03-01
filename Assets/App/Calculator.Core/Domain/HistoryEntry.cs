using System;

namespace Calculator.Core.Domain
{

public sealed class HistoryEntry
{
    public HistoryEntry(string expression, string output, bool isError, DateTime createdAtUtc)
    {
        Expression = expression ?? string.Empty;
        Output = output ?? string.Empty;
        IsError = isError;
        CreatedAtUtc = createdAtUtc;
    }

    public string Expression { get; }

    public string Output { get; }

    public bool IsError { get; }

    public DateTime CreatedAtUtc { get; }
}

}
