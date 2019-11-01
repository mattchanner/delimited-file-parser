namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.Linq;
    using System.Reactive;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class RegexValidationFailuresInCsvTest : DelimitedInputParserTests<RegexValidationFailuresInCsvTest.TestRecord>
    {
        public override string Csv => "StringProperty\r12345\rnot a number\r";

        public override TestRecord[] Expected => new[]
        {
            new TestRecord { StringProperty = "12345"},
            new TestRecord { StringProperty = "not a number" },
        };

        [TestMethod]
        public void With_a_csv_containing_regex_validation_errors()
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
                        if ((row.LineNumber - 2) == 0)
                        {
                            row.Success.Should().BeTrue();
                        }
                        else
                        {
                            row.Success.Should().BeFalse();
                            row.FieldErrors.Count().Should().Be(1);
                            row.FieldErrors.First().ErrorMessage.Should().Be("Invalid Number");
                        }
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
            [RegexValidator("[0-9]", "Invalid Number")]
            public string StringProperty { get; set; }
        }
    }
}
