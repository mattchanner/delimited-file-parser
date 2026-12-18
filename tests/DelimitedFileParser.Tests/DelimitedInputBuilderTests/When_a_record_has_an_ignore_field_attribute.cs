namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class IgnoreFieldAttributeTest
    {
        [Fact]
        public void When_a_record_has_an_ignore_field_attribute()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(0);
        }

        public class Record
        {
            [IgnoreField]
            public bool Property { get; set; }
        }
    }
}
