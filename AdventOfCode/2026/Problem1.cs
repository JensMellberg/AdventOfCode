using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.TwentySix
{
    public class Problem1 : IntegerProblem
    {
        public override SolvedStatus SolvedStatus => SolvedStatus.TwoStars;

        public override void Solve(IEnumerable<int> testData)
        {
            var groupedTestData = testData.GroupBy(x => x).ToList();
            PrintResult(MultiplyFirstThreeGroups(groupedTestData.OrderByDescending(x => x.Count())));
            PrintResult(MultiplyFirstThreeGroups(groupedTestData.OrderBy(x => x.Count())));
        }

        private int MultiplyFirstThreeGroups(IOrderedEnumerable<IGrouping<int, int>> elements) => elements.Select(x => x.First()).Take(3).Aggregate((a, b) => a * b);
    }
}
