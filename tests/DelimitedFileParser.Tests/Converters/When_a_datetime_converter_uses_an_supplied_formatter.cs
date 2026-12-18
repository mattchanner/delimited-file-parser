namespace DelimitedFileParser.Tests.Converters
{
    using System.Globalization;
    using DelimitedFileParser.FieldConverters;
    using DelimitedFileParser.Tests.Utilities;
    using FluentAssertions;
    using Xunit;

    public class DateTimeConverterUSLocaleUKFormatterTest
    {
        [Fact]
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
