namespace RPL.DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using RPL.DelimitedFileParser.Tests.Utilities;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class RegexFieldValidatorWithNullOrEmptyValueTest
    {
        [TestMethod]
        public void With_a_regex_field_validator_and_a_null_value()
        {
            var errors = new List<string>();

            bool result = new RegexFieldValidator(
                new Regex("[0-9]"), "Invalid number provided").Validate(
                null,
                PropertyUtilities.DummyPropertyMap(),
                errors);

            result.Should().BeTrue();
            errors.Count.Should().Be(0);
        }
    }
}
