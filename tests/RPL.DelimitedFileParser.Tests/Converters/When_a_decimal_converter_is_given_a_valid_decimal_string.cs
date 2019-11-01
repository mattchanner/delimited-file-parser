namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class DecimalConverterPositiveTest
    {
        [TestMethod]
        public void When_a_decimal_converter_is_given_a_valid_decimal_string()
        {
            var result = new DecimalConverter(false).ConvertField("123.456");

            result.Success.Should().BeTrue();
            result.SourceValue.Should().Be("123.456");
            result.Result.As<decimal>().Should().Be(123.456m);
        }
    }
}
