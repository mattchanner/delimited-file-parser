namespace RPL.DelimitedFileParser.Tests.Attributes
{
    using System.Linq;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class AllowedValuesAttributeToFieldValidatorTest
    {
        [TestMethod]
        public void With_an_allowed_values_validator()
        {
            var attr = new AllowedValuesAttribute("one", "two");
            var validator = (AllowedValuesFieldValidator)attr.CreateValidator();

            validator.AllowedValues.Any(v => v == "one").Should().BeTrue();
            validator.AllowedValues.Any(v => v == "two").Should().BeTrue();
        }
    }
}