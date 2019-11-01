namespace RPL.DelimitedFileParser.Tests.Attributes
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Validation;

    [TestClass]
    public class NumericValidatorAttributeToFieldValidatorTest
    {
        [TestMethod]
        public void With_a_numeric_field_attribute()
        {
            var attr = new NumericValidatorAttribute(10d, 20d);
            var validator = (NumericFieldValidator)attr.CreateValidator();

            validator.MinValue.Should().Be(10m);
            validator.MaxValue.Should().Be(20m);
        }
    }
}
