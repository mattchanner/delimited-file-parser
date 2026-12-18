namespace DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using DelimitedFileParser.Tests.Utilities;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class NumericFieldValidatorTooLargeTest
    {
        [Fact]
        public void With_a_numeric_field_validator_and_a_value_too_large()
        {
            var errors = new List<string>();

            bool result = new NumericFieldValidator(10m, 20m).Validate("30", TestContexts.Validation(), errors);

            result.Should().BeFalse();
            errors.Count.Should().Be(1);
        }
    }
}
