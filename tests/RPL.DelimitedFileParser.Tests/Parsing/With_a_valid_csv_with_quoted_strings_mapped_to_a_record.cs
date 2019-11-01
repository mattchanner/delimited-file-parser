namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.Reactive;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class DelimitedFileParserValidCsvWithQuotes : DelimitedInputParserTests<DelimitedFileParserValidCsvWithQuotes.TestRecord>
    {
        public override string Csv => "IntProperty,StringProperty\r\n-2,\'single quoted, string\'\r2122,\"double quoted, with , delimiter\"\n";

        public override TestRecord[] Expected => new[]
        {
            new TestRecord { IntProperty = -2, StringProperty = "single quoted, string" },
            new TestRecord { IntProperty = 2122, StringProperty = "double quoted, with , delimiter" },
        };

        [TestMethod]
        public void With_a_valid_csv_with_quoted_strings_mapped_to_a_record()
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

                        row.Result.IntProperty.Should().Be(expected.IntProperty);
                        row.Result.StringProperty.Should().Be(expected.StringProperty);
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
            public int IntProperty { get; set; }

            public string StringProperty { get; set; }
        }
    }
}
