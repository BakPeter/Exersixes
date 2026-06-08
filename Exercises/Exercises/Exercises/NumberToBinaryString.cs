using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercises.Exercises;

public static class NumberToBinaryString
{
    public static string Execute(int n)
    {
        return Convert.ToString(n, 2);
    }

    public static string ToBinaryString(int number)
    {
        if (number == 0)
        {
            return "0";
        }

        var sb = new StringBuilder();

        while (number > 0)
        {
            sb.Insert(0, number % 2);
            number /= 2;
        }

        return sb.ToString();
    }
}