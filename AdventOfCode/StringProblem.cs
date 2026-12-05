namespace AdventOfCode
{
	public abstract class StringProblem : Problem<string>
	{
		protected override string ParseDataLine(string line)
		{
			return line;
		}
	}
}
