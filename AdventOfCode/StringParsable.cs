namespace AdventOfCode
{
	public class StringParsable : Parsable
	{
		public string Value { get; set; }

		public override void ParseFromLine(string line)
		{
			this.Value = line;
		}
	}
}
