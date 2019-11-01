namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class BooleanConverterNegativeTest
    {
        [TestMethod]
        public void When_a_bool_converter_is_given_an_invalid_bool_string()
        {
            var result = new BooleanConverter(false).ConvertField("not a boolean");

            result.Success.Should().BeFalse();
            result.Result.Should().BeNull();
        }
    }
}
