namespace RPL.DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Tests.Utilities;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class NumericFieldValidatorTooLargeTest
    {
        [TestMethod]
        public void With_a_numeric_field_validator_and_a_value_too_large()
        {
            var errors = new List<string>();

            bool result = new NumericFieldValidator(10m, 20m).Validate("30", PropertyUtilities.DummyPropertyMap(), errors);

            result.Should().BeFalse();
            errors.Count.Should().Be(1);
        }
    }
}