namespace Exercises.Exercises;

public static class ReversePolishNotation
{
    public static int EvaluateRpn(IReadOnlyList<string> tokens)
    {
        var stack = new Stack<int>();

        foreach (var token in tokens)
        {
            if (int.TryParse(token, out var number))
            {
                stack.Push(number);
                continue;
            }

            var right = stack.Pop();
            var left = stack.Pop();

            var result = token switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => left / right,
                _ => throw new InvalidOperationException($"Invalid operator: {token}")
            };

            stack.Push(result);
        }

        return stack.Pop();
    }

}