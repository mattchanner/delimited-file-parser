namespace DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using DelimitedFileParser.Tests.Utilities;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class AllowedValuesFieldValidatorNotInRangeTest
    {
        [Fact]
        public void With_an_allowed_values_validator_and_value_not_present()
        {
            var errors = new List<string>();

            bool result = new AllowedValuesFieldValidator(new[] { "one", "two" }).Validate(
                "not in list",
                TestContexts.Validation(),
                errors
            );

            result.Should().BeFalse();
            errors.Count.Should().Be(1);
        }
    }
}
