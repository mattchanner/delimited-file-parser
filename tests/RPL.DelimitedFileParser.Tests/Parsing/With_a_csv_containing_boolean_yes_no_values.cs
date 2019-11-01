namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.Reactive;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class DelimitedFileParserWithBoolYesNoCsv : DelimitedInputParserTests<DelimitedFileParserWithBoolYesNoCsv.TestRecord>
    {
        public override string Csv => "Boolean1,Boolean2\r\nYes,no\r\nno,yes";

        public override TestRecord[] Expected => new[]
        {
            new TestRecord { Boolean1 = true, Boolean2 = false },
            new TestRecord { Boolean1 = false, Boolean2 = true }
        };

        [TestMethod]
        public void With_a_csv_containing_boolean_yes_no_values()
        {
            IDelimitedFileParser<TestRecord> parser =
                DelimitedInputBuilder
                    .For<TestRecord>()
                    .MapFromAttributes()
                    .Build();

            parser.RowParsed.Subscribe(
                Observer.Create<ParsedRowResult<TestRecord>>(
                    row =>
                    {
                        row.Success.Should().BeTrue();

                        TestRecord expected = this.Expected[row.LineNumber - 2];

                        row.Result.Boolean1.Should().Be(expected.Boolean1);
                        row.Result.Boolean2.Should().Be(expected.Boolean2);
                    },
                    error =>
                    {
                        Assert.Fail($"Unexpected exception raised: {error.ToString()}");
                    },
                    () => { }));

            parser.ParseStream(this.CreateStream());
        }

        public class TestRecord
        {
            public bool Boolean1 { get; set; }

            public bool Boolean2 { get; set; }
        }
    }
}