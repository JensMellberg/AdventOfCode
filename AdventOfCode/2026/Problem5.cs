using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.TwentySix
{
    public class Problem5 : StringProblem
    {
        public override SolvedStatus SolvedStatus => SolvedStatus.TwoStars;

        public override void Solve(IEnumerable<string> testData)
        {
            var buttons = testData.Single().Split(' ').Select(ButtonFromString);
            long lessThanThreeSum = 0;
            long totalSum = 0;
            var triedNumbers = new HashSet<long>();
            var numbersQueue = new Queue<(int presses, long number)>();
            numbersQueue.Enqueue((0, 0));
            while (numbersQueue.Count > 0)
            {
                (var presses, var number) = numbersQueue.Dequeue();
                if (!triedNumbers.Add(number))
                {
                    continue;
                }

                totalSum += number;
                if (presses < 4)
                {
                    lessThanThreeSum += number;
                }

                foreach (var button in buttons)
                {
                    var newNumber = button.Push(number);
                    if (newNumber < 10000)
                    {
                        numbersQueue.Enqueue((presses + 1, newNumber));
                    }
                }
            }

            PrintResult(lessThanThreeSum);
            PrintResult(totalSum);
        }

        private IButton ButtonFromString(string text)
        {
            var innerText = text[1..^1];
            if (innerText[0] == '/')
            {
                return new DivisionButton(innerText[1] - '0');
            }
            else if (innerText[0] == '*')
            {
                return new MultiplicationButton(innerText[1] - '0');
            }
            else if (innerText == "oct")
            {
                return new OctalButton();
            }
            else if (innerText == "bksp")
            {
                return new RemoverButton();
            }
            else if (innerText.Length == 1)
            {
                return new AppendButton(innerText[0] - '0');
            }
            else
            {
                return new ReplaceButton(innerText[0], innerText[3]);
            }
        }

        private interface IButton
        {
            public long Push(long number);
        }
        
        private class DivisionButton(int divider) : IButton
        {
            public long Push(long number) => number / divider;
        }

        private class MultiplicationButton(int multiplier) : IButton
        {
            public long Push(long number) => number * multiplier;
        }

        private class AppendButton(int append) : IButton
        {
            public long Push(long number) => number == 0 ? append : number * 10 + append;
        }

        private class ReplaceButton(char from, char to) : IButton
        {
            public long Push(long number) => long.Parse(number.ToString().Replace(from, to));
        }

        private class OctalButton() : IButton
        {
            public long Push(long number) => long.Parse(Convert.ToString(number, 8));
        }

        private class RemoverButton() : IButton
        {
            public long Push(long number) => number / 10;
        }
    }
}
