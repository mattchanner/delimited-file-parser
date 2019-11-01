namespace RPL.DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Tests.Utilities;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class AllowedValuesFieldValidatorInRangeTest
    {
        [TestMethod]
        public void With_an_allowed_values_validator_and_value_present()
        {
            var errors = new List<string>();

            bool result = new AllowedValuesFieldValidator(
                    new[] { "one", "two" })
                .Validate(
                    "one",
                    PropertyUtilities.DummyPropertyMap(),
                    errors);

            result.Should().BeTrue();
            errors.Count.Should().Be(0);
        }
    }
}
