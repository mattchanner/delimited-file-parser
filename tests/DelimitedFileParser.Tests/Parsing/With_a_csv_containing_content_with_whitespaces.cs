namespace DelimitedFileParser.Tests.Parsing
{
    using FluentAssertions;
    using Xunit;

    public class CsvWithWhitespaceTest
    {
        [Fact]
        public void With_a_csv_containing_content_with_whitespaces()
        {
            var rows = ParserTestHelpers.ParseAll<CsvData>("Col1,Col2\n white space , another \n");

            rows.Should().ContainSingle();
            rows[0].Result.Col1.Should().Be("white space");
            rows[0].Result.Col2.Should().Be("another");
        }

        [Fact]
        public void With_a_csv_containing_content_with_whitespaces_in_quotes()
        {
            var rows = ParserTestHelpers.ParseAll<CsvData>("Col1,Col2\n\" white space \", \" another \" \n");

            rows.Should().ContainSingle();
            rows[0].Result.Col1.Should().Be(" white space ");
            rows[0].Result.Col2.Should().Be(" another ");
        }

        public class CsvData
        {
            public string Col1 { get; set; }

            public string Col2 { get; set; }
        }
    }
}
