using Calculator.Presentation;
using Shared.Dialogs;

namespace Calculator.Root
{

public sealed class CalculatorUiReferences
{
    public CalculatorUiReferences(CalculatorView calculatorView, MessageDialogView dialogView)
    {
        CalculatorView = calculatorView;
        DialogView = dialogView;
    }

    public CalculatorView CalculatorView { get; }

    public MessageDialogView DialogView { get; }
}

}
