namespace RPL.DelimitedFileParser.Tests.Converters
{
    using System;
    using System.Globalization;
    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.FieldConverters;
    using RPL.DelimitedFileParser.Tests.Utilities;

    [TestClass]
    public class DateTimeConverterPositiveTest
    {
        [TestMethod]
        public void When_a_datetime_converter_is_given_a_valid_date_string()
        {
            using (new LocaleSwitcher(CultureInfo.CreateSpecificCulture("en=-GB")))
            {
                var result = new DateTimeConverter(false, "d", null).ConvertField("26/03/2009");

                result.Success.Should().BeTrue();
                result.Result.As<DateTime>().Year.Should().Be(2009);
                result.Result.As<DateTime>().Day.Should().Be(26);
                result.Result.As<DateTime>().Month.Should().Be(3);
            }            
        }
    }
}
