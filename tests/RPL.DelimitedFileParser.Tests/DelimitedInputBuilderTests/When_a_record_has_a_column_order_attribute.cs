namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class ColumnOrderTest
    {
        [TestMethod]
        public void When_a_record_has_a_column_order_attribute()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].DisplayPosition.HasValue.Should().BeTrue();
            mappings[0].DisplayPosition.GetValueOrDefault().Should().Be(10);
        }

        public class Record
        {
            [ColumnOrder(10)]
            public int Number { get; set; }
        }
    }
}
