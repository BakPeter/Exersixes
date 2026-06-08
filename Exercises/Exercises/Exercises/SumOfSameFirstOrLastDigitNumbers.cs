namespace Exercises.Exercises;

internal class SumOfSameFirstOrLastDigitNumbers
{
    public static int MaxPairSum(int[] numbers)
    {
        var maxByFirstDigit = new int[10];
        var maxByLastDigit = new int[10];

        Array.Fill(maxByFirstDigit, int.MinValue);
        Array.Fill(maxByLastDigit, int.MinValue);

        int maxSum = -1;

        foreach (int num in numbers)
        {
            int firstDigit = GetFirstDigit(num);
            int lastDigit = Math.Abs(num) % 10;

            if (maxByFirstDigit[firstDigit] != int.MinValue)
            {
                maxSum = Math.Max(
                    maxSum,
                    num + maxByFirstDigit[firstDigit]);
            }

            if (maxByLastDigit[lastDigit] != int.MinValue)
            {
                maxSum = Math.Max(
                    maxSum,
                    num + maxByLastDigit[lastDigit]);
            }

            maxByFirstDigit[firstDigit] =
                Math.Max(maxByFirstDigit[firstDigit], num);

            maxByLastDigit[lastDigit] =
                Math.Max(maxByLastDigit[lastDigit], num);
        }

        return maxSum;
    }

    private static int GetFirstDigit(int num)
    {
        num = Math.Abs(num);

        while (num >= 10)
        {
            num /= 10;
        }

        return num;
    }

    public static int Execute(List<int> ints)
    {
        if (ints.Count == 0)
        {
            return 0;
        }

        var firstDigitCounts = new Dictionary<int, int>();
        var lastDigitCounts = new Dictionary<int, int>();

        foreach (var number in ints)
        {
            var absoluteNumber = Math.Abs(number);
            var firstDigit = GetFirstDigit(absoluteNumber);
            var lastDigit = absoluteNumber % 10;

            firstDigitCounts[firstDigit] = firstDigitCounts.GetValueOrDefault(firstDigit) + 1;
            lastDigitCounts[lastDigit] = lastDigitCounts.GetValueOrDefault(lastDigit) + 1;
        }

        var sum = 0;

        foreach (var number in ints)
        {
            var absoluteNumber = Math.Abs(number);
            var firstDigit = GetFirstDigit(absoluteNumber);
            var lastDigit = absoluteNumber % 10;

            if (firstDigitCounts[firstDigit] > 1 || lastDigitCounts[lastDigit] > 1)
            {
                sum += number;
            }
        }

        return sum;
    }
}