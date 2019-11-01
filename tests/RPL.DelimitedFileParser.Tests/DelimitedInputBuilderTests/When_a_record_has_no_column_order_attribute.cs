namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class ColumnOrderTestNoAttribute
    {
        [TestMethod]
        public void When_a_record_has_no_column_order_attribute()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].DisplayPosition.HasValue.Should().BeTrue();
            mappings[0].DisplayPosition.GetValueOrDefault().Should().Be(int.MaxValue);
        }

        public class Record
        {
            public int Number { get; set; }
        }
    }
}
