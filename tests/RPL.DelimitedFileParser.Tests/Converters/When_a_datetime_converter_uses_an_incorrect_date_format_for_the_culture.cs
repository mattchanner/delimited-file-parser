namespace RPL.DelimitedFileParser.Tests.Converters
{
    using System.Globalization;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;
    using RPL.DelimitedFileParser.Tests.Utilities;

    [TestClass]
    public class DateTimeConverterUSLocaleTest
    {
        [TestMethod]
        public void When_a_datetime_converter_uses_an_incorrect_date_format_for_the_culture()
        {
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");

            var dateFormat = new DateTimeFormatInfo();
            dateFormat.FullDateTimePattern = "dddd, mmmm dd, yyyy h:mm:ss tt";
            dateFormat.ShortDatePattern = "MM/dd/yyyy";
            
            culture.DateTimeFormat = dateFormat;

            using (new LocaleSwitcher(culture))
            {
                var result = new DateTimeConverter(false, null, null).ConvertField("28/04/2018");
                result.Success.Should().BeFalse();
            }
        }
    }
}