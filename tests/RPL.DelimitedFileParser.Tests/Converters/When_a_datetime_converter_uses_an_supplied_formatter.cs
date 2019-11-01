namespace RPL.DelimitedFileParser.Tests.Converters
{
    using System.Globalization;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;
    using RPL.DelimitedFileParser.Tests.Utilities;

    [TestClass]
    public class DateTimeConverterUSLocaleUKFormatterTest
    {
        [TestMethod]
        public void When_a_datetime_converter_uses_an_supplied_formatter()
        {
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");

            var dateFormat = new DateTimeFormatInfo();
            dateFormat.FullDateTimePattern = "dddd, mmmm dd, yyyy h:mm:ss tt";
            dateFormat.ShortDatePattern = "MM/dd/yyyy";

            culture.DateTimeFormat = dateFormat;

            using (new LocaleSwitcher(culture))
            {
                var result = new DateTimeConverter(false, "dd/MM/yyyy", null).ConvertField("28/04/2018");
                result.Success.Should().BeTrue();
            }
        }
    }
}