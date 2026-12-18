namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class NullableDateTimeConverterTest
    {
        [Fact]
        public void When_a_record_has_a_nullable_datetime_property()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(DateTime?));
        }

        public class Record
        {
            public DateTime? DateTimeProperty { get; set; }
        }
    }
}
