namespace DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using DelimitedFileParser.Tests.Utilities;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class RegexFieldValidatorTest
    {
        [Fact]
        public void With_a_regex_field_validator()
        {
            var errors = new List<string>();

            bool result = new RegexFieldValidator(new Regex("[0-9]"), "Invalid number provided").Validate(
                "abcd",
                TestContexts.Validation(),
                errors
            );

            result.Should().BeFalse();
            errors.Count.Should().Be(1);
            errors[0].Should().Be("Invalid number provided");
        }
    }
}
