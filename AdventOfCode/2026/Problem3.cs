using System.Collections.Generic;

namespace AdventOfCode.TwentySix
{
    public class Problem3 : StringProblem
    {
        public override SolvedStatus SolvedStatus => SolvedStatus.TwoStars;

        public override void Solve(IEnumerable<string> testData)
        {
            var matrix = Matrix.FromTestInput<char>(testData);
            var squares = 0;
            var rotatedSquares = 0;
            for (var x = 0; x < matrix.ColumnCount; x++)
            {
                for (var y = 0; y < matrix.RowCount; y++)
                {
                    if (matrix[x, y] == '#')
                    {
                        for (var newX = x + 1; newX < matrix.ColumnCount; newX++)
                        {
                            for (var newY = y; newY < matrix.RowCount; newY++)
                            {
                                if (matrix[newX, newY] == '#')
                                {
                                    var diffX = newX - x;
                                    var diffY = newY - y;
                                    var leftBottomX = x - diffY;
                                    var leftBottomY = y + diffX;
                                    if (matrix.IsInBounds(leftBottomX, leftBottomY) && matrix[leftBottomX, leftBottomY] == '#' &&
                                        matrix.IsInBounds(leftBottomX + diffX, leftBottomY + diffY) && matrix[leftBottomX + diffX, leftBottomY + diffY] == '#')
                                    {
                                        rotatedSquares++;
                                        if (diffY == 0)
                                        {
                                            squares++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            PrintResult(squares);
            PrintResult(rotatedSquares);
        }
    }
}
