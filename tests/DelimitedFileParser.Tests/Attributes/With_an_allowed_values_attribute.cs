namespace DelimitedFileParser.Tests.Attributes
{
    using System.Linq;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class AllowedValuesAttributeToFieldValidatorTest
    {
        [Fact]
        public void With_an_allowed_values_validator()
        {
            var attr = new AllowedValuesAttribute("one", "two");
            var validator = (AllowedValuesFieldValidator)attr.CreateValidator();

            validator.AllowedValues.Any(v => v == "one").Should().BeTrue();
            validator.AllowedValues.Any(v => v == "two").Should().BeTrue();
        }
    }
}
