namespace DelimitedFileParser.Tests.Converters
{
    using DelimitedFileParser.FieldConverters;
    using FluentAssertions;
    using Xunit;

    public class GuidConverterNegativeTest
    {
        [Fact]
        public void When_a_guid_converter_is_given_an_invalid_guid_string()
        {
            var result = new GuidConverter(false).ConvertField("not a guid");

            result.Success.Should().BeFalse();
            result.SourceValue.Should().Be("not a guid");
        }
    }
}
