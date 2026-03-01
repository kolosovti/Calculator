using Calculator.Core.Domain;
using Calculator.Core.Ports;

namespace Calculator.Core.UseCases
{

public sealed class PersistCalculatorStateUseCase
{
    private readonly ICalculatorStateStorage stateStorage;

    public PersistCalculatorStateUseCase(ICalculatorStateStorage stateStorage)
    {
        this.stateStorage = stateStorage;
    }

    public void Execute(CalculatorState state)
    {
        if (state == null)
        {
            return;
        }

        stateStorage.Save(state);
    }
}

}
