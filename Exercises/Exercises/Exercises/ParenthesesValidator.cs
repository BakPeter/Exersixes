namespace Exercises.Exercises;

public static class ParenthesesValidator
{
    public static bool IsValidParentheses(string str)
    {
        var stack = new Stack<char>();

        var pairs = new Dictionary<char, char>
        {
            [')'] = '(',
            [']'] = '[',
            ['}'] = '{',
            ['>'] = '<'
        };

        bool closedRoot = false;

        foreach (char c in str)
        {
            if (pairs.ContainsValue(c))
            {
                if (closedRoot)
                {
                    return false;
                }

                stack.Push(c);
            }
            else if (pairs.ContainsKey(c))
            {
                if (stack.Count == 0)
                {
                    return false;
                }

                if (stack.Pop() != pairs[c])
                {
                    return false;
                }

                if (stack.Count == 0)
                {
                    closedRoot = true;
                }
            }
        }

        return closedRoot && stack.Count == 0;
    }
    public static bool Execute(string str)
    {
        var stack = new Stack<char>();

        foreach (char c in str)
        {
            switch (c)
            {
                case '(':
                case '[':
                case '{':
                case '<':
                    stack.Push(c);
                    break;

                case ')':
                    if (stack.Count == 0 || stack.Pop() != '(')
                    {
                        return false;
                    }
                    break;

                case ']':
                    if (stack.Count == 0 || stack.Pop() != '[')
                    {
                        return false;
                    }
                    break;

                case '}':
                    if (stack.Count == 0 || stack.Pop() != '{')
                    {
                        return false;
                    }
                    break;

                case '>':
                    if (stack.Count == 0 || stack.Pop() != '<')
                    {
                        return false;
                    }
                    break;
            }
        }

        return stack.Count == 0;

    }
}