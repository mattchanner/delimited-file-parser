namespace DelimitedFileParser.Tests.Attributes
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class RegexValidatorAttributeToFieldValidatorTest
    {
        [Fact]
        public void With_a_regex_validator_attribute()
        {
            var attr = new RegexValidatorAttribute("[0-9]", "Invalid field value found, expected only numbers");
            var validator = attr.CreateValidator() as RegexFieldValidator;

            validator.Should().NotBeNull();
            validator?.ErrorMessage.Should().Be("Invalid field value found, expected only numbers");
        }
    }
}
