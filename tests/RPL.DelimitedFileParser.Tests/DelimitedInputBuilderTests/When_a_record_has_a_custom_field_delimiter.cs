namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class FieldDelimiterAttributeTest
    {
        [TestMethod]
        public void When_a_record_has_a_custom_field_delimiter()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            builder.Delimiter.Should().Be('|');
        }

        [FieldDelimiter('|')]
        public class Record
        {
            public bool Property { get; set; }
        }
    }
}