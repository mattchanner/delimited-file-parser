namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class AllowedAttributeBuilderTest
    {
        [TestMethod]
        public void When_a_record_has_an_allowed_values_attribute()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Validators.Count.Should().Be(1);
            mappings[0].Validators[0].Should().BeOfType<AllowedValuesFieldValidator>();
        }

        public class Record
        {
            [AllowedValues("one", "two")]
            public string StringProperty { get; set; }
        }
    }
}

