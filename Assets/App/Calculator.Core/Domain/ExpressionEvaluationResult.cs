namespace Calculator.Core.Domain
{

public sealed class ExpressionEvaluationResult
{
    private ExpressionEvaluationResult(bool isSuccess, string resultText)
    {
        IsSuccess = isSuccess;
        ResultText = resultText;
    }

    public bool IsSuccess { get; }

    public string ResultText { get; }

    public static ExpressionEvaluationResult Success(string resultText)
    {
        return new ExpressionEvaluationResult(true, resultText);
    }

    public static ExpressionEvaluationResult Error()
    {
        return new ExpressionEvaluationResult(false, "Error");
    }
}

}
