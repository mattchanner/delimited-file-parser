namespace DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using DelimitedFileParser.Tests.Utilities;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class RegexFieldValidatorWithNullOrEmptyValueTest
    {
        [Fact]
        public void With_a_regex_field_validator_and_a_null_value()
        {
            var errors = new List<string>();

            bool result = new RegexFieldValidator(new Regex("[0-9]"), "Invalid number provided").Validate(
                null,
                TestContexts.Validation(),
                errors
            );

            result.Should().BeTrue();
            errors.Count.Should().Be(0);
        }
    }
}
