namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class Int32FieldConverterPositiveTest
    {
        [Fact]
        public void When_an_int32_converter_is_given_a_valid_int_string()
        {
            var result = new IntegerConverter(false).ConvertField("12345");

            result.Success.Should().BeTrue();
            result.SourceValue.Should().Be("12345");
            result.Result.As<int>().Should().Be(12345);
        }
    }
}
