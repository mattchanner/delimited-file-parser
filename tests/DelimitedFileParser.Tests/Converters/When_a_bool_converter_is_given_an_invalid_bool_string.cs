namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class BooleanConverterNegativeTest
    {
        [Fact]
        public void When_a_bool_converter_is_given_an_invalid_bool_string()
        {
            var result = new BooleanConverter(false).ConvertField("not a boolean");

            result.Success.Should().BeFalse();
            result.Result.Should().BeNull();
        }
    }
}
