namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class DecimalConverterNegativeTest
    {
        [TestMethod]
        public void When_a_decimal_converter_is_given_an_invalid_decimal_string()
        {
            var result = new DecimalConverter(false).ConvertField("not a decimal string");
            result.Success.Should().BeFalse();
        }
    }
}
