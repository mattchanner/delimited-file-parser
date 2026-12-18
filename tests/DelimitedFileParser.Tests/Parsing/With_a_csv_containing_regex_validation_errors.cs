namespace DelimitedFileParser.Tests.Parsing
{
    using DelimitedFileParser.Attributes;
    using FluentAssertions;
    using Xunit;

    public class RegexValidationFailuresInCsvTest
    {
        [Fact]
        public void With_a_csv_containing_regex_validation_errors()
        {
            var rows = ParserTestHelpers.ParseAll<TestRecord>("StringProperty\r12345\rnot a number\r");

            rows.Should().HaveCount(2);
            rows[0].Success.Should().BeTrue();
            rows[0].LineNumber.Should().Be(2);
            rows[1].Success.Should().BeFalse();
            rows[1].LineNumber.Should().Be(3);
            rows[1].FieldErrors.Should().ContainSingle().Which.ErrorMessage.Should().Be("Invalid Number");
        }

        public class TestRecord
        {
            [RegexValidator("[0-9]", "Invalid Number")]
            public string StringProperty { get; set; }
        }
    }
}
