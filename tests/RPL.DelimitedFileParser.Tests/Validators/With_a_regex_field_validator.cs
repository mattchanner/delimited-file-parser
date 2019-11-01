namespace RPL.DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using RPL.DelimitedFileParser.Tests.Utilities;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class RegexFieldValidatorTest
    {
        [TestMethod]
        public void With_a_regex_field_validator()
        {
            var errors = new List<string>();

            bool result = new RegexFieldValidator(
                new Regex("[0-9]"), "Invalid number provided").Validate(
                    "abcd", 
                    PropertyUtilities.DummyPropertyMap(), 
                    errors);

            result.Should().BeFalse();
            errors.Count.Should().Be(1);
            errors[0].Should().Be("Invalid number provided");
        }
    }
}
