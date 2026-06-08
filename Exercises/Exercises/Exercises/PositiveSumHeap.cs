namespace Exercises.Exercises;

public static class PositiveSumHeap
{
    public static int Execute(int[] nums)
    {
        var sum = 0;
        var moves = 0;

        var negatives = new PriorityQueue<int, int>();

        foreach (var num in nums)
        {
            sum += num;

            if (num < 0)
            {
                negatives.Enqueue(num, num);
            }

            if (sum < 0)
            {
                var moved = negatives.Dequeue();

                sum -= moved; 
                
                moves++;
            }
        }

        return moves;
    }


}