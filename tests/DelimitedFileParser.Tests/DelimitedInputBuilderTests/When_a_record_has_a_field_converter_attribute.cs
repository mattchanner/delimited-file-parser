namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class CustomFieldConverterAttributeTest
    {
        [Fact]
        public void When_a_record_has_a_field_converter_attribute()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();
            mappings[0].Converter.As<DateTimeConverter>().Format.Should().Be("d");
        }

        public class Record
        {
            [FieldConverter(ConversionType.DateTime, "d")]
            public DateTime Date { get; set; }
        }
    }
}
