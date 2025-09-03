using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace InterviewSolutions
{
    public static class MaxIncreasingSubArraySolver
    {
        public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                return "[]";

            var best = new List<int>();
            var current = new List<int> { numbers[0] };

            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > numbers[i - 1])
                {
                    current.Add(numbers[i]);
                }
                else
                {
                    if (current.Sum() > best.Sum())
                        best = new List<int>(current);
                    current.Clear();
                    current.Add(numbers[i]);
                }
            }

            if (current.Sum() > best.Sum())
                best = new List<int>(current);

            return JsonSerializer.Serialize(best);
        }
    }
}
