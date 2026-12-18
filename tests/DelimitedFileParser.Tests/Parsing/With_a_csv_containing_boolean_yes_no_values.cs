namespace DelimitedFileParser.Tests.Parsing
{
    using FluentAssertions;
    using Xunit;

    public class DelimitedFileParserWithBoolYesNoCsv
    {
        [Fact]
        public void With_a_csv_containing_boolean_yes_no_values()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>("Boolean1,Boolean2\r\nYes,no\r\nno,yes");

            rows.Should().HaveCount(2);
            rows.Should().OnlyContain(r => r.Success);
            rows[0].Result.Should().BeEquivalentTo(new TestRecord { Boolean1 = true, Boolean2 = false });
            rows[1].Result.Should().BeEquivalentTo(new TestRecord { Boolean1 = false, Boolean2 = true });
        }

        public class TestRecord
        {
            public bool Boolean1 { get; set; }

            public bool Boolean2 { get; set; }
        }
    }
}
