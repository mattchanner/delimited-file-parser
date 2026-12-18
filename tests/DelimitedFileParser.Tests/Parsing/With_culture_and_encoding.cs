namespace DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using DelimitedFileParser.Tests.Utilities;
    using FluentAssertions;
    using Xunit;

    public class CultureAndEncodingTests
    {
        [Fact]
        public void Values_are_parsed_with_the_culture_from_the_attribute()
        {
            using (new LocaleSwitcher(CultureInfo.GetCultureInfo("en-US")))
            {
                var rows = ParserTestHelpers.ParseAll<GermanRecord>("Amount;When\n\"1.234,5\";31.12.2020\n");

                rows[0].Success.Should().BeTrue();
                rows[0].Result.Amount.Should().Be(1234.5m);
                rows[0].Result.When.Should().Be(new DateTime(2020, 12, 31));
            }
        }

        [Fact]
        public void Values_are_parsed_with_the_culture_from_the_builder()
        {
            var parser = DelimitedInputBuilder
                .For<PlainRecord>()
                .MapFromAttributes()
                .WithCulture(CultureInfo.GetCultureInfo("fr-FR"))
                .Build();

            var rows = parser.Parse(new StringReader("Amount\n\"3,5\"\n")).ToList();

            rows[0].Result.Amount.Should().Be(3.5m);
        }

        [Fact]
        public void The_current_culture_is_used_by_default()
        {
            using (new LocaleSwitcher(CultureInfo.GetCultureInfo("fr-FR")))
            {
                var rows = ParserTestHelpers.ParseAll<PlainRecord>("Amount\n\"3,5\"\n");

                rows[0].Result.Amount.Should().Be(3.5m);
            }
        }

        [Fact]
        public void A_byte_order_mark_is_detected_and_stripped()
        {
            byte[] bytes = Encoding.Unicode.GetPreamble().Concat(Encoding.Unicode.GetBytes("Amount\n1\n")).ToArray();

            var rows = ParserTestHelpers.ParserFor<PlainRecord>().Parse(new MemoryStream(bytes)).ToList();

            rows.Should().ContainSingle().Which.Result.Amount.Should().Be(1m);
        }

        [Fact]
        public void An_explicit_encoding_is_used_when_there_is_no_byte_order_mark()
        {
            var latin1 = Encoding.Latin1;
            byte[] bytes = latin1.GetBytes("Name\nCafé\n");

            var rows = ParserTestHelpers.ParserFor<NameRecord>().Parse(new MemoryStream(bytes), latin1).ToList();

            rows[0].Result.Name.Should().Be("Café");
        }

        [FieldDelimiter(';')]
        [Culture("de-DE")]
        public class GermanRecord
        {
            public decimal Amount { get; set; }

            public DateTime When { get; set; }
        }

        public class PlainRecord
        {
            public decimal Amount { get; set; }
        }

        public class NameRecord
        {
            public string Name { get; set; }
        }
    }
}
