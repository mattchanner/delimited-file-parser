namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class DateTimeConverterWithDisplayFormatTest
    {
        [TestMethod]
        public void When_a_datetime_converter_is_given_an_alternate_format_for_error_reporting()
        {
            var result = new DateTimeConverter(false, "d", "dd/mm/yyyy").ConvertField("not a date");

            result.Success.Should().BeFalse();
            result.ErrorMessage.Should().Contain("dd/mm/yyyy");
        }
    }
}