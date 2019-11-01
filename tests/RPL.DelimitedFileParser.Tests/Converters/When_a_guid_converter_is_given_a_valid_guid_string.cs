namespace RPL.DelimitedFileParser.Tests.Converters
{
    using System;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;

    [TestClass]
    public class GuidConverterPositiveTest
    {
        [TestMethod]
        public void When_a_guid_converter_is_given_a_valid_guid_string()
        {
            Guid source = Guid.NewGuid();

            var result = new GuidConverter(false).ConvertField(source.ToString());

            result.Success.Should().BeTrue();
            result.Result.As<Guid>().Should().Be(source);
            result.SourceValue.Should().Be(source.ToString());
        }
    }
}
