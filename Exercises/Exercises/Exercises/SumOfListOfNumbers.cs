using System.Reflection.Metadata;

namespace Exercises.Exercises;

public class SumOfListOfNumbers
{
    public static List<int> Execute(
        IReadOnlyList<int> a,
        IReadOnlyList<int> b)
    {
        //  { 1, 2, 3 } { 4, 9 }
        var result = new List<int>();

        var carry = 0;

        var indexA = a.Count - 1;
        var indexB = b.Count - 1;

        while (indexB >= 0 || indexA >= 0)
        {
            var digitA = indexA >= 0 ? a[indexA] : 0;
            var digitB = indexB >= 0 ? b[indexB] : 0;
        
            var sum = digitA + digitB + carry;
            result.Add(sum % 10);
            carry = sum / 10;

            indexA--;
            indexB--;
        }

        return result;
    }
}