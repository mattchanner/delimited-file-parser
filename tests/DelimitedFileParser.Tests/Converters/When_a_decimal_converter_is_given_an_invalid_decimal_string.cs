namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class DecimalConverterNegativeTest
    {
        [Fact]
        public void When_a_decimal_converter_is_given_an_invalid_decimal_string()
        {
            var result = new DecimalConverter(false).ConvertField("not a decimal string");
            result.Success.Should().BeFalse();
        }
    }
}
