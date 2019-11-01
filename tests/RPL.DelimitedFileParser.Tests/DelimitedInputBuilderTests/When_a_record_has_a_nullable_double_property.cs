namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class NullableDoubleConverterTest
    {
        [TestMethod]
        public void When_a_record_has_a_nullable_double_property()
        {
            DelimitedInputBuilder<Record> builder =
                DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(double?));
        }

        public class Record
        {
            public double? Property { get; set; }
        }
    }
}