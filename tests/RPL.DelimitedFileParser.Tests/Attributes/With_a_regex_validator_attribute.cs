namespace RPL.DelimitedFileParser.Tests.Attributes
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class RegexValidatorAttributeToFieldValidatorTest
    {
        [TestMethod]
        public void With_a_regex_validator_attribute()
        {
            var attr = new RegexValidatorAttribute("[0-9]", "Invalid field value found, expected only numbers");
            var validator = attr.CreateValidator() as RegexFieldValidator;

            validator.Should().NotBeNull();
            validator?.ErrorMessage.Should().Be("Invalid field value found, expected only numbers");
        }
    }
}
