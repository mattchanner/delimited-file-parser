namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;
    using System.IO;
    using System.Linq;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class BuildParserTests
    {
        [Fact]
        public void Two_properties_mapped_to_the_same_column_are_rejected()
        {
            Action act = () => DelimitedInputBuilder.For<DuplicateColumns>().MapFromAttributes().Build();

            act.Should().Throw<DuplicateColumnNameException>().Which.ColumnName.Should().BeEquivalentTo("value");
        }

        [Fact]
        public void Building_without_mappings_is_rejected()
        {
            Action act = () => DelimitedInputBuilder.For<DuplicateColumns>().Build();

            act.Should().Throw<InvalidOperationException>().WithMessage("*MapFromAttributes*");
        }

        [Fact]
        public void A_quote_character_equal_to_the_delimiter_is_rejected()
        {
            Action act = () =>
                DelimitedInputBuilder.For<ReadOnlyAndWriteOnly>().MapFromAttributes().WithQuoteCharacter(',').Build();

            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void Read_only_write_only_and_static_properties_are_not_mapped()
        {
            var mappings = DelimitedInputBuilder.For<ReadOnlyAndWriteOnly>().MapFromAttributes().Mappings();

            mappings.Select(m => m.ColumnName).Should().Equal("Normal");
        }

        [Fact]
        public void A_date_conversion_discards_the_time()
        {
            var converter = (DateTimeConverter)
                DelimitedInputBuilder
                    .For<Dates>()
                    .MapFromAttributes()
                    .Mappings()
                    .Single(m => m.ColumnName == "Date")
                    .Converter;

            converter.DateOnly.Should().BeTrue();
            converter.ConvertField("2020-01-02 13:45").Result.Should().Be(new DateTime(2020, 1, 2));
        }

        [Fact]
        public void A_guid_conversion_type_restricts_the_format()
        {
            var parser = DelimitedInputBuilder.For<Guids>().MapFromAttributes().Build();
            Guid id = Guid.NewGuid();

            var rows = parser.Parse(new StringReader($"Id\n{id:N}\n{id:D}\n")).ToList();

            rows[0].Result.Id.Should().Be(id);
            rows[1].Success.Should().BeFalse();
            rows[1].FieldErrors[0].ErrorMessage.Should().Contain("format of N");
        }

        [Fact]
        public void A_guid_conversion_type_on_a_non_guid_property_is_rejected()
        {
            Action act = () => DelimitedInputBuilder.For<BadGuid>().MapFromAttributes();

            act.Should().Throw<InvalidConversionTypeException>();
        }

        public class DuplicateColumns
        {
            public string Value { get; set; }

            [ColumnName("value")]
            public string Other { get; set; }
        }

        public class ReadOnlyAndWriteOnly
        {
            private string writeOnly;

            public static string Static { get; set; }

            public string Normal { get; set; }

            public string ReadOnly => this.writeOnly;

            public string WriteOnly
            {
                set => this.writeOnly = value;
            }
        }

        public class Dates
        {
            [FieldConverter(ConversionType.Date, "yyyy-MM-dd HH:mm")]
            public DateTime Date { get; set; }
        }

        public class Guids
        {
            [FieldConverter(ConversionType.Guid, "N")]
            public Guid? Id { get; set; }
        }

        public class BadGuid
        {
            [FieldConverter(ConversionType.Guid, "N")]
            public string Id { get; set; }
        }
    }
}
