namespace RPL.DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Tests.Utilities;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class AllowedValuesFieldValidatorNotInRangeTest
    {
        [TestMethod]
        public void With_an_allowed_values_validator_and_value_not_present()
        {
            var errors = new List<string>();

            bool result = new AllowedValuesFieldValidator(
                new[] { "one", "two" })
                .Validate(
                    "not in list", 
                    PropertyUtilities.DummyPropertyMap(), 
                    errors);

            result.Should().BeFalse();
            errors.Count.Should().Be(1);
        }
    }
}