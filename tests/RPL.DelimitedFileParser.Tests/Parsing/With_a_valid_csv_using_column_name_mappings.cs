namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.Reactive;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class DelimitedFileWithColumnMappingsTest : 
        DelimitedInputParserTests<DelimitedFileWithColumnMappingsTest.ExampleRecord>
    {
        public override ExampleRecord[] Expected => new[]
            {
                new ExampleRecord { Number = 12.345m },
                new ExampleRecord { Number = -3.1412m }
            };

        public override string Csv => "Decimal Column\n12.345\n-3.1412";

        [TestMethod]
        public void With_a_valid_csv_using_column_name_mappings()
        {
            IDelimitedFileParser<ExampleRecord> parser =
                DelimitedInputBuilder
                    .For<ExampleRecord>()
                    .MapFromAttributes()
                    .Build();

            parser.RowParsed.Subscribe(
                Observer.Create<ParsedRowResult<ExampleRecord>>(
                    row =>
                        {
                            row.Success.Should().BeTrue();

                            ExampleRecord expected = this.Expected[row.LineNumber - 2];

                            row.Result.Number.Should().Be(expected.Number);
                        },
                    error =>
                        {
                            Assert.Fail($"Unexpected exception raised: {error.ToString()}");
                        },
                    () => { }));

            parser.ParseStream(this.CreateStream());
        }
    
        public class ExampleRecord
        {
            [RequiredField]
            [ColumnName("Decimal Column")]
            public decimal Number { get; set; }
        }
    }
}
