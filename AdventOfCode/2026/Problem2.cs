using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AdventOfCode.TwentySix
{
    public class Problem2 : StringProblem
    {
        public override SolvedStatus SolvedStatus => SolvedStatus.TwoStars;

        private readonly Dictionary<char, int> Indexes = new Dictionary<char, int>
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 }
        };

        public override void Solve(IEnumerable<string> testData)
        {
            var instructions = testData.Single();
            CalculateDistance(instructions);
            instructions = Rearrange(instructions);
            CalculateDistance(instructions);
        }

        private void CalculateDistance(string instructions)
        {
            var total = 0;
            var currentPosition = 0;

            foreach (var input in instructions)
            {
                var indexWeGoTo = Indexes[input];
                if (indexWeGoTo > currentPosition)
                {
                    total += indexWeGoTo - currentPosition;
                }
                else
                {
                    total += 6 - currentPosition + indexWeGoTo;
                }

                currentPosition = indexWeGoTo;
            }

            PrintResult(total);
        }

        private string Rearrange(string instructions)
        {
            var result = new StringBuilder();
            var arrangeOrder = "rvbgyo";
            foreach (var target in arrangeOrder)
            {
                var occurrencesOfTarget = instructions.Count(x => x == target);
                result.Append(string.Join("", Enumerable.Repeat(target, occurrencesOfTarget)));
            }

            return result.ToString();
        }
    }
}
