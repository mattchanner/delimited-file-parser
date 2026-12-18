namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class Int32FieldConverterNegativeTest
    {
        [Fact]
        public void When_an_int32_converter_is_given_an_invalid_int_string()
        {
            var result = new IntegerConverter(false).ConvertField("not an int32");

            result.Success.Should().BeFalse();
        }
    }
}
