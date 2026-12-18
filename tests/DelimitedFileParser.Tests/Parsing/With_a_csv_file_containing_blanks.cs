namespace DelimitedFileParser.Tests.Parsing
{
    using FluentAssertions;
    using Xunit;

    public class CsvWithBlankEntriesTest
    {
        [Fact]
        public void With_a_csv_file_containing_blanks()
        {
            var rows = ParserTestHelpers.ParseAll<Record>("A,B,C,D\n,,c,\n");

            rows.Should().ContainSingle();
            rows[0].Result.A.Should().BeEmpty();
            rows[0].Result.B.Should().BeEmpty();
            rows[0].Result.C.Should().Be("c");
            rows[0].Result.D.Should().BeEmpty();
        }

        [Fact]
        public void With_blank_lines_between_rows_they_are_skipped_but_counted()
        {
            var rows = ParserTestHelpers.ParseAll<Record>("\r\nA,B\r\n\r\n1,2\r\n\r\n3,4\r\n");

            rows.Should().HaveCount(2);
            rows[0].LineNumber.Should().Be(4);
            rows[1].LineNumber.Should().Be(6);
        }

        public class Record
        {
            public string A { get; set; }

            public string B { get; set; }

            public string C { get; set; }

            public string D { get; set; }
        }
    }
}
