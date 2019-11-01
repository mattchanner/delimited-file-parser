namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class IgnoreFieldAttributeTest
    {
        [TestMethod]
        public void When_a_record_has_an_ignore_field_attribute()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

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