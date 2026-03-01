using System.Globalization;

namespace Calculator.Core.Domain
{

public static class AdditionExpressionEvaluator
{
    public static ExpressionEvaluationResult Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return ExpressionEvaluationResult.Error();
        }

        string sanitized = expression.Trim();
        int plusIndex = sanitized.IndexOf('+');

        if (plusIndex <= 0 || plusIndex != sanitized.LastIndexOf('+') || plusIndex >= sanitized.Length - 1)
        {
            return ExpressionEvaluationResult.Error();
        }

        string leftPart = sanitized.Substring(0, plusIndex);
        string rightPart = sanitized.Substring(plusIndex + 1);

        if (!ContainsOnlyDigits(leftPart) || !ContainsOnlyDigits(rightPart))
        {
            return ExpressionEvaluationResult.Error();
        }

        if (!long.TryParse(leftPart, NumberStyles.None, CultureInfo.InvariantCulture, out long leftValue))
        {
            return ExpressionEvaluationResult.Error();
        }

        if (!long.TryParse(rightPart, NumberStyles.None, CultureInfo.InvariantCulture, out long rightValue))
        {
            return ExpressionEvaluationResult.Error();
        }

        try
        {
            long result = checked(leftValue + rightValue);
            return ExpressionEvaluationResult.Success(result.ToString(CultureInfo.InvariantCulture));
        }
        catch
        {
            return ExpressionEvaluationResult.Error();
        }
    }

    private static bool ContainsOnlyDigits(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        foreach (char character in value)
        {
            if (!char.IsDigit(character))
            {
                return false;
            }
        }

        return true;
    }
}

}
