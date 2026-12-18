namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class RequiredFieldAttributeTest
    {
        [Fact]
        public void When_a_record_has_a_required_attribute()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].IsRequired.Should().BeTrue();
        }

        public class Record
        {
            [RequiredField]
            public bool Property { get; set; }
        }
    }
}
