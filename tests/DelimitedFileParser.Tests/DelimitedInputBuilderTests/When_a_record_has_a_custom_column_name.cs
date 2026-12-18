namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class ColumnNameAttributeTest
    {
        [Fact]
        public void When_a_record_has_a_custom_column_name()
        {
            var mappings = DelimitedInputBuilder.For<Record>().MapFromAttributes().Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].ColumnName.Should().Be("Property Name");
        }

        public class Record
        {
            [ColumnName("Property Name")]
            public bool Property { get; set; }
        }
    }
}
