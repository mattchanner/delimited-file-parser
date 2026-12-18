namespace DelimitedFileParser.Tests.Parsing
{
    using System.Linq;
    using DelimitedFileParser.Attributes;
    using FluentAssertions;
    using Xunit;

    public class DelimitedFileWithColumnMappingsTest
    {
        [Fact]
        public void With_a_valid_csv_using_column_name_mappings()
        {
            var rows = ParserTestHelpers.ParseAll<ExampleRecord>("Decimal Column\n12.345\n-3.1412");

            rows.Should().OnlyContain(r => r.Success);
            rows.Select(r => r.Result.Number).Should().Equal(12.345m, -3.1412m);
        }

        [Culture("")]
        public class ExampleRecord
        {
            [RequiredField]
            [ColumnName("Decimal Column")]
            public decimal Number { get; set; }
        }
    }
}
