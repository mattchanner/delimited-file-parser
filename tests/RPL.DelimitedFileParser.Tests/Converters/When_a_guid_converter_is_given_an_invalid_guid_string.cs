namespace RPL.DelimitedFileParser.Tests.Converters
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class GuidConverterNegativeTest
    {
        [TestMethod]
        public void When_a_guid_converter_is_given_an_invalid_guid_string()
        {
            var result = new GuidConverter(false).ConvertField("not a guid");

            result.Success.Should().BeFalse();
            result.SourceValue.Should().Be("not a guid");
        }
    }
}