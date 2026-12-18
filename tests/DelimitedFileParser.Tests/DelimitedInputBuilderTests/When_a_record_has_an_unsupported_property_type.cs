namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Builder;
    using Xunit;

    public class UnsupportedPropertyTypeExceptionTest
    {
        [Fact]
        public void When_a_record_has_an_unsupported_property_type()
        {
            DelimitedInputBuilder<UnsupportedProperty> builder = DelimitedInputBuilder.For<UnsupportedProperty>();

            Assert.Throws<UnsupportedPropertyTypeException>(() => builder.MapFromAttributes());
        }

        public class UnsupportedProperty
        {
            public object UnsupportedType { get; set; }
        }
    }
}
