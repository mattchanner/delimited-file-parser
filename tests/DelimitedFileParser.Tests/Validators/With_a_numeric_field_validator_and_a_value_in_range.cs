namespace DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using DelimitedFileParser.Tests.Utilities;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class NumericFieldValidatorInRangeTest
    {
        [Fact]
        public void With_a_numeric_field_validator_and_a_value_in_range()
        {
            var errors = new List<string>();

            bool result = new NumericFieldValidator(10m, 20m).Validate("10.567", TestContexts.Validation(), errors);

            result.Should().BeTrue();
            errors.Count.Should().Be(0);
        }
    }
}
