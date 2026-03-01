using Calculator.Core.Domain;

namespace Calculator.Core.Ports
{

public interface ICalculatorStateStorage
{
    CalculatorState Load();

    void Save(CalculatorState state);
}

}
