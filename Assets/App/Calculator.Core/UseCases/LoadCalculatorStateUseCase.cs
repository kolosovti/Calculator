using Calculator.Core.Domain;
using Calculator.Core.Ports;

namespace Calculator.Core.UseCases
{

public sealed class LoadCalculatorStateUseCase
{
    private readonly ICalculatorStateStorage stateStorage;

    public LoadCalculatorStateUseCase(ICalculatorStateStorage stateStorage)
    {
        this.stateStorage = stateStorage;
    }

    public CalculatorState Execute()
    {
        CalculatorState loadedState = stateStorage.Load();
        return loadedState ?? new CalculatorState();
    }
}

}
