namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class BooleanConverterPositiveYesNoTest
    {
        [TestMethod]
        public void When_a_bool_converter_is_given_a_yes_no_string()
        {
            new BooleanConverter(false).ConvertField("Yes").Result.As<bool>().Should().BeTrue();
            new BooleanConverter(false).ConvertField("no").Result.As<bool>().Should().BeFalse();

        }
    }
}