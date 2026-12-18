namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class NullableBooleanConverterTest
    {
        [Fact]
        public void When_a_record_has_a_nullable_bool_property()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(bool?));
        }

        public class Record
        {
            public bool? Property { get; set; }
        }
    }
}
