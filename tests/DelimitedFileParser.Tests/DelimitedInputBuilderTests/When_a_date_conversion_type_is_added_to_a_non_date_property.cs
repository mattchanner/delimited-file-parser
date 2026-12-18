namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Builder;
    using Xunit;

    public class InvalidConversionTypeExceptionTests
    {
        [Fact]
        public void When_a_date_conversion_type_is_added_to_a_non_date_property()
        {
            Assert.Throws<InvalidConversionTypeException>(() =>
                DelimitedInputBuilder.For<ConversionTestClass>().MapFromAttributes()
            );
        }

        public class ConversionTestClass
        {
            [FieldConverter(ConversionType.Date, "d")]
            public string StringPropertyWithDateConverterField { get; set; }
        }
    }
}
