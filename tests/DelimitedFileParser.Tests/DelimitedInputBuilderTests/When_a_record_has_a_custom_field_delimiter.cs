namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class FieldDelimiterAttributeTest
    {
        [Fact]
        public void When_a_record_has_a_custom_field_delimiter()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            builder.Delimiter.Should().Be('|');
        }

        [FieldDelimiter('|')]
        public class Record
        {
            public bool Property { get; set; }
        }
    }
}
