// See https://aka.ms/new-console-template for more information
using Exercises.Exercises;
using System.Diagnostics.CodeAnalysis;

namespace Exercises;

internal static class App
{
    internal static void Run()
    {
        // Console.WriteLine(ExcludeStrings.Execute("AACDB", "AB", "CD"));
        // Console.WriteLine(ExcludeStrings.Execute("AACDB", "AA", "CD"));
        // Console.WriteLine(SumOfSameFirstOrLastDigitNumbers.Execute([19, 15, 109, 309]));
        // Console.WriteLine(SumOfSameFirstOrLastDigitNumbers.MaxPairSum([19, 15, 109, 309]));
        // Console.WriteLine(ParenthesesValidator.Execute("()[]{}<>"));
        
        var result = SumOfListOfNumbers.Execute(new List<int> { 1, 2, 3 }, new List<int> { 4, 9 }).Select(i => i.ToString());
        Console.WriteLine(string.Join(" ", result.Select(i=>i.ToString())));
    }
}