namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class NullableInt32ConverterTest
    {
        [TestMethod]
        public void When_a_record_has_a_nullable_int32_property()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(int?));
        }

        public class Record
        {
            public int? Int32Property { get; set; }
        }
    }
}
