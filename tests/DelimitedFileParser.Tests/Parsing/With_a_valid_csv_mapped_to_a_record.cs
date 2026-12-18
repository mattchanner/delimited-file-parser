namespace DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.Linq;
    using FluentAssertions;
    using Xunit;

    public class DelimitedFileParserWithValidCsv
    {
        private const string Csv = "IntProperty,StringProperty\r\n1,a string\r\n2,string 2";

        [Fact]
        public void With_a_valid_csv_mapped_to_a_record()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>(Csv);

            rows.Select(r => r.LineNumber).Should().Equal(2, 3);
            rows.Should().OnlyContain(r => r.Success);
            rows.Select(r => r.Result)
                .Should()
                .BeEquivalentTo(
                    new[]
                    {
                        new TestRecord { IntProperty = 1, StringProperty = "a string" },
                        new TestRecord { IntProperty = 2, StringProperty = "string 2" },
                    },
                    o => o.WithStrictOrdering()
                );
            rows[0].Fields.Should().Contain("IntProperty", "1").And.Contain("StringProperty", "a string");
        }

        [Fact]
        public void With_a_parser_reused_for_a_second_stream_with_reordered_columns()
        {
            var parser = ParserTestHelpers.ParserFor<TestRecord>();

            var first = parser.Parse(ParserTestHelpers.ToStream(Csv)).ToList();
            var second = parser.Parse(ParserTestHelpers.ToStream("StringProperty,IntProperty\nthird,3\n")).ToList();

            first.Should().HaveCount(2);
            second.Should().ContainSingle();
            second[0].Result.Should().BeEquivalentTo(new TestRecord { IntProperty = 3, StringProperty = "third" });
        }

        [Fact]
        public void With_header_names_in_a_different_case_and_padded_with_whitespace()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>(" intproperty , STRINGPROPERTY\n5,x");

            rows.Should().ContainSingle().Which.Result.IntProperty.Should().Be(5);
        }

        [Fact]
        public void With_a_stream_the_stream_is_left_open()
        {
            var stream = ParserTestHelpers.ToStream(Csv);

            ParserTestHelpers.ParserFor<TestRecord>().Parse(stream).ToList();

            stream.CanRead.Should().BeTrue();
        }

        [Fact]
        public void Enumerating_a_stream_result_twice_reads_from_where_the_stream_is()
        {
            var stream = ParserTestHelpers.ToStream(Csv);
            var rows = ParserTestHelpers.ParserFor<TestRecord>().Parse(stream);

            rows.Should().HaveCount(2);

            // The first enumeration left the stream at its end, so the second finds no header row
            Action again = () => rows.ToList();
            again.Should().Throw<InvalidFileHeaderRowException>();

            stream.Position = 0;
            rows.Should().HaveCount(2);
        }

        public class TestRecord
        {
            public int IntProperty { get; set; }

            public string StringProperty { get; set; }
        }
    }
}
