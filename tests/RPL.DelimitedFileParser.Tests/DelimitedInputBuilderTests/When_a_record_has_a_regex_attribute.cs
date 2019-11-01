namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class RegExValidatorAttributeTest
    {
        [TestMethod]
        public void When_a_record_has_a_regex_attribute()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Validators.Count.Should().Be(1);
            mappings[0].Validators[0].Should().BeOfType<RegexFieldValidator>();
        }

        public class Record
        {
            [RegexValidator("[0-9]", "Invalid number")]
            public string StringProperty { get; set; }
        }
    }
}
