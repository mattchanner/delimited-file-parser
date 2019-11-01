namespace RPL.DelimitedFileParser.Tests.Validator
{
    using System.Collections.Generic;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Tests.Utilities;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class NumericFieldValidatorInRangeTest
    {
        [TestMethod]
        public void With_a_numeric_field_validator_and_a_value_in_range()
        {
            var errors = new List<string>();

            bool result = new NumericFieldValidator(10m, 20m).Validate("10.567", PropertyUtilities.DummyPropertyMap(), errors);

            result.Should().BeTrue();
            errors.Count.Should().Be(0);
        }
    }
}
