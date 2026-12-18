namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class DateTimeConverterNegativeTest
    {
        [Fact]
        public void When_a_datetime_converter_is_given_an_invalid_date_string()
        {
            var result = new DateTimeConverter(false, "d", null).ConvertField("not a date");

            result.Success.Should().BeFalse();
        }
    }
}
