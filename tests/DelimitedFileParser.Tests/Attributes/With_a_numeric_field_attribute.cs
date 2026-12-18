namespace DelimitedFileParser.Tests.Attributes
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class NumericValidatorAttributeToFieldValidatorTest
    {
        [Fact]
        public void With_a_numeric_field_attribute()
        {
            var attr = new NumericValidatorAttribute(10d, 20d);
            var validator = (NumericFieldValidator)attr.CreateValidator();

            validator.MinValue.Should().Be(10m);
            validator.MaxValue.Should().Be(20m);
        }
    }
}
