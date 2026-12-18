namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class ColumnOrderTestNoAttribute
    {
        [Fact]
        public void When_a_record_has_no_column_order_attribute()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].DisplayPosition.Should().Be(int.MaxValue);
        }

        public class Record
        {
            public int Number { get; set; }
        }
    }
}
