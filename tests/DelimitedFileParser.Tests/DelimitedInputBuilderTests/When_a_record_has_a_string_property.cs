namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class StringConverterTest
    {
        [Fact]
        public void When_a_record_has_a_string_property()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(string));
        }

        public class Record
        {
            public string StringProperty { get; set; }
        }
    }
}
