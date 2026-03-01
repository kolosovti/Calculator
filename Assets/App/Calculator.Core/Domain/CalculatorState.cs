using System.Collections.Generic;
using System.Linq;

namespace Calculator.Core.Domain
{

public sealed class CalculatorState
{
    private readonly List<HistoryEntry> historyEntries;

    public CalculatorState(string currentInput = "", IEnumerable<HistoryEntry> history = null)
    {
        CurrentInput = currentInput ?? string.Empty;
        historyEntries = history?.ToList() ?? new List<HistoryEntry>();
    }

    public string CurrentInput { get; private set; }

    public IReadOnlyList<HistoryEntry> History => historyEntries;

    public void SetCurrentInput(string currentInput)
    {
        CurrentInput = currentInput ?? string.Empty;
    }

    public void AddHistoryEntry(HistoryEntry entry)
    {
        if (entry == null)
        {
            return;
        }

        historyEntries.Add(entry);
    }
}

}
