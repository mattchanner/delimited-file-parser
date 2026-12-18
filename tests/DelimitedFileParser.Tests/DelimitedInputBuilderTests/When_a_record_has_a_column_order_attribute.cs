namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class ColumnOrderTest
    {
        [Fact]
        public void When_a_record_has_a_column_order_attribute()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].DisplayPosition.Should().Be(10);
        }

        public class Record
        {
            [ColumnOrder(10)]
            public int Number { get; set; }
        }
    }
}
