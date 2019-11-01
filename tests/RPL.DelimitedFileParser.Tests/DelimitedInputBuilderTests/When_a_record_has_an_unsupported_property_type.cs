namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class UnsupportedPropertyTypeExceptionTest
    {
        [TestMethod, ExpectedException(typeof(UnsupportedPropertyTypeException))]
        public void When_a_record_has_an_unsupported_property_type()
        {
            DelimitedInputBuilder<UnsupportedProperty> builder = DelimitedInputBuilder.For<UnsupportedProperty>();

            builder.MapFromAttributes();
        }

        public class UnsupportedProperty
        {
            public object UnsupportedType { get; set; }
        }
    }
}
