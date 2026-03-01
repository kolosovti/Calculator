using System;
using System.Collections.Generic;

namespace Calculator.Presentation
{

public interface ICalculatorView
{
    event Action<string> InputChanged;

    event Action ResultRequested;

    string GetInput();

    void SetInput(string value);

    void SetHistoryLines(IReadOnlyList<string> lines);
}

}
