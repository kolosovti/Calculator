using System;
using Calculator.Core.Domain;

namespace Calculator.Core.UseCases
{

public sealed class SubmitExpressionUseCase
{
    public SubmitExpressionResult Execute(CalculatorState state)
    {
        if (state == null)
        {
            return null;
        }

        string expression = state.CurrentInput ?? string.Empty;
        ExpressionEvaluationResult evaluationResult = AdditionExpressionEvaluator.Evaluate(expression);

        HistoryEntry historyEntry = new HistoryEntry(
            expression,
            evaluationResult.ResultText,
            !evaluationResult.IsSuccess,
            DateTime.UtcNow);

        state.AddHistoryEntry(historyEntry);

        return new SubmitExpressionResult(historyEntry, !evaluationResult.IsSuccess, expression);
    }
}

}
