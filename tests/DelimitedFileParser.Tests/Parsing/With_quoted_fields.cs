namespace DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.Linq;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class QuotedFieldTests
    {
        [Fact]
        public void Quoted_fields_may_contain_delimiters()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>(
                "IntProperty,StringProperty\r\n-2,\"quoted, string\"\r2122,\"double quoted, with , delimiter\"\n"
            );

            rows.Select(r => r.Result.StringProperty)
                .Should()
                .Equal("quoted, string", "double quoted, with , delimiter");
            rows.Select(r => r.Result.IntProperty).Should().Equal(-2, 2122);
            rows.Should().OnlyContain(r => r.Success);
        }

        [Fact]
        public void A_quote_inside_an_unquoted_field_is_literal_text()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>(
                "StringProperty,IntProperty\nO'Brien,40\nSay \"hi\",30\nJones,20\n"
            );

            rows.Select(r => r.Result.StringProperty).Should().Equal("O'Brien", "Say \"hi\"", "Jones");
            rows.Select(r => r.Result.IntProperty).Should().Equal(40, 30, 20);
        }

        [Fact]
        public void A_doubled_quote_inside_a_quoted_field_is_an_escaped_quote()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>(
                "StringProperty,IntProperty\n\"Say \"\"hi\"\"\",40\n\"\"\"\",1\n"
            );

            rows.Select(r => r.Result.StringProperty).Should().Equal("Say \"hi\"", "\"");
            rows.Should().OnlyContain(r => r.Success);
        }

        [Fact]
        public void A_quoted_field_may_span_lines_and_line_numbers_track_physical_lines()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>(
                "StringProperty,IntProperty\r\n\"line one\r\nline two\",1\r\nnext,2\r\n"
            );

            rows.Should().HaveCount(2);
            rows[0].Result.StringProperty.Should().Be("line one\r\nline two");
            rows[0].LineNumber.Should().Be(2);
            rows[1].LineNumber.Should().Be(4);
        }

        [Fact]
        public void A_quoted_last_field_does_not_produce_an_extra_empty_field()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>("IntProperty,StringProperty\r\n1,\"x\"\r\n");

            rows.Should().ContainSingle();
            rows[0].Fields.Should().HaveCount(2);
        }

        [Fact]
        public void An_unterminated_quote_throws_a_format_exception_with_the_line_number()
        {
            var parser = ParserTestHelpers.ParserFor<TestRecord>();
            var stream = ParserTestHelpers.ToStream("IntProperty,StringProperty\n1,ok\n2,\"never closed\n3,x\n");

            Action act = () => parser.Parse(stream).ToList();

            act.Should().Throw<DelimitedFileFormatException>().Which.LineNumber.Should().Be(3);
        }

        [Fact]
        public void Single_quotes_can_be_configured_with_an_attribute()
        {
            var rows = ParserTestHelpers.ParseAll<SingleQuotedRecord>("Name,Note\n'Smith, J','It''s here'\n");

            rows.Should().ContainSingle();
            rows[0].Result.Name.Should().Be("Smith, J");
            rows[0].Result.Note.Should().Be("It's here");
        }

        [Fact]
        public void Quoting_can_be_disabled()
        {
            var parser = DelimitedInputBuilder.For<TestRecord>().MapFromAttributes().WithQuoteCharacter(null).Build();

            var rows = parser.Parse(ParserTestHelpers.ToStream("StringProperty,IntProperty\n\"a\",1\n")).ToList();

            rows[0].Result.StringProperty.Should().Be("\"a\"");
        }

        [Fact]
        public void A_tab_delimiter_is_not_treated_as_whitespace()
        {
            var rows = ParserTestHelpers.ParseAll<TabRecord>("A\tB\n\t2\n");

            rows.Should().ContainSingle();
            rows[0].Result.A.Should().BeEmpty();
            rows[0].Result.B.Should().Be("2");
        }

        [Fact]
        public void Records_are_split_correctly_when_they_straddle_the_read_buffer()
        {
            string longValue = new('x', 10_000);
            string csv = $"StringProperty,IntProperty\r\n\"{longValue}\"\"\",1\r\n{longValue},2\r\n";

            var rows = ParserTestHelpers.ParseAll<TestRecord>(csv);

            rows.Select(r => r.Result.StringProperty).Should().Equal(longValue + "\"", longValue);
            rows.Select(r => r.LineNumber).Should().Equal(2, 3);
        }

        public class TestRecord
        {
            public int IntProperty { get; set; }

            public string StringProperty { get; set; }
        }

        [QuoteCharacter('\'')]
        public class SingleQuotedRecord
        {
            public string Name { get; set; }

            public string Note { get; set; }
        }

        [FieldDelimiter('\t')]
        public class TabRecord
        {
            public string A { get; set; }

            public string B { get; set; }
        }
    }
}
