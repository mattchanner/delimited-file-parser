namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;
    using FluentAssertions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class NullableDateTimeConverterTest
    {
        [TestMethod]
        public void When_a_record_has_a_nullable_datetime_property()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(DateTime?));
        }

        public class Record
        {
            public DateTime? DateTimeProperty { get; set; }
        }
    }
}
