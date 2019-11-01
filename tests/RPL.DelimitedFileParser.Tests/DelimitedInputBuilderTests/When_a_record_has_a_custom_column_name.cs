namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class ColumnNameAttributeTest
    {
        [TestMethod]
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
