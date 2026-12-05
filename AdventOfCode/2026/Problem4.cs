using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.TwentySix
{
    public class Problem4 : ObjectProblem<BarCode>
    {
        public override SolvedStatus SolvedStatus => SolvedStatus.TwoStars;

        public override void Solve(IEnumerable<BarCode> testData)
        {
            var testDataList = testData.ToList();
            PrintResult(testDataList.Sum(x => x.MinInstructions()));
            var longBarCode = new BarCode()
            {
                BarCodeSequence = string.Join("", testData.Select(x => x.BarCodeSequence))
            };

            PrintResult(longBarCode.MinInstructions());
        }
    }

    public class BarCode : Parsable
    {
        public string BarCodeSequence { get; set; }

        public override void ParseFromLine(string line)
        {
            BarCodeSequence = line;
            base.ParseFromLine(line);
        }

        public int MinInstructions()
        {
            for (var i = 1; i < BarCodeSequence.Length; i++)
            {
                var pattern = BarCodeSequence[..i];
                if (CanCodeRepeat(pattern))
                {
                    return pattern.Length;
                }
            }

            return BarCodeSequence.Length;
        }

        private bool CanCodeRepeat(string pattern)
        {
            for (var pi = 0; pi < pattern.Length; pi++)
            {
                var patternChar = pattern[pi]; 
                if (patternChar == '?' && pi + pattern.Length < BarCodeSequence.Length)
                {
                    patternChar = GetPossibleCharacterForRepeatCode(pi);
                }

                for (var ci = pi + pattern.Length; ci < BarCodeSequence.Length; ci += pattern.Length)
                {
                    if (BarCodeSequence[ci] != patternChar && BarCodeSequence[ci] != '?')
                    {
                        return false;
                    }
                }
            }

            return true;

            char GetPossibleCharacterForRepeatCode(int patternIndex)
            {
                var futureIndex = patternIndex + pattern.Length;
                while (futureIndex < BarCodeSequence.Length && BarCodeSequence[futureIndex] == '?')
                {
                    futureIndex += pattern.Length;
                }

                if (futureIndex < BarCodeSequence.Length)
                {
                    return BarCodeSequence[futureIndex];
                }
                else
                {
                    // No more non ? in code so doesn't matter which letter.
                    return 'r';
                }
            }
        }
    }
}
