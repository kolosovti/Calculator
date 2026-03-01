using Calculator.Core.Domain;

namespace Calculator.Core.UseCases
{

public sealed class UpdateInputDraftUseCase
{
    public void Execute(CalculatorState state, string input)
    {
        if (state == null)
        {
            return;
        }

        state.SetCurrentInput(input);
    }
}

}
