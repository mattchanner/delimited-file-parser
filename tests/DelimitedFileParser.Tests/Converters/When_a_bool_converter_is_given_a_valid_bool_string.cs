namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class BooleanConverterPositiveTest
    {
        [Fact]
        public void When_a_bool_converter_is_given_a_valid_bool_string()
        {
            var result = new BooleanConverter(false).ConvertField(bool.TrueString);

            result.Success.Should().BeTrue();
            result.SourceValue.Should().Be(bool.TrueString);
            result.Result.As<bool>().Should().BeTrue();
        }
    }
}
