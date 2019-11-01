namespace RPL.DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;

    [TestClass]
    public class InvalidConversionTypeExceptionTests
    {
        [TestMethod]
        [ExpectedException(typeof(InvalidConversionTypeException))]
        public void When_a_date_conversion_type_is_added_to_a_non_date_property()
        {
            DelimitedInputBuilder.For<ConversionTestClass>().MapFromAttributes();
        }

        public class ConversionTestClass
        {
            [FieldConverter(ConversionType.Date, "d")]
            public string StringPropertyWithDateConverterField { get; set; }
        }
    }
}
