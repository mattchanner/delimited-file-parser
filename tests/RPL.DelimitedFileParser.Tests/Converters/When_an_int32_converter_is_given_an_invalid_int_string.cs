namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class Int32FieldConverterNegativeTest
    {
        [TestMethod]
        public void When_an_int32_converter_is_given_an_invalid_int_string()
        {
            var result = new IntegerConverter(false).ConvertField("not an int32");

            result.Success.Should().BeFalse();
        }
    }
}