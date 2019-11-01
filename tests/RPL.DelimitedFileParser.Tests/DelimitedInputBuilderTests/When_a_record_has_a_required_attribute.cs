namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class RequiredFieldAttributeTest
    {
        [TestMethod]
        public void When_a_record_has_a_required_attribute()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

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
