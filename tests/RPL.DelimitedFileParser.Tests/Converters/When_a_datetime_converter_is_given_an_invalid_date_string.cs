namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class DateTimeConverterNegativeTest
    {
        [TestMethod]
        public void When_a_datetime_converter_is_given_an_invalid_date_string()
        {
            var result = new DateTimeConverter(false, "d", null).ConvertField("not a date");

            result.Success.Should().BeFalse();
        }
    }
}