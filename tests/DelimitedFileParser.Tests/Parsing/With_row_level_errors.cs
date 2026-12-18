namespace DelimitedFileParser.Tests.Parsing
{
    using DelimitedFileParser.Attributes;
    using FluentAssertions;
    using Xunit;

    public class RowLevelErrorTests
    {
        [Fact]
        public void A_short_row_reports_missing_required_fields()
        {
            var rows = ParserTestHelpers.ParseAll<Person>("Age,Name\n40\n");

            rows.Should().ContainSingle();
            rows[0].Success.Should().BeFalse();
            rows[0].FieldErrors.Should().ContainSingle().Which.PropertyName.Should().Be("Name");
            rows[0].Result.Age.Should().Be(40);
        }

        [Fact]
        public void A_short_row_leaves_missing_optional_fields_unset_without_errors()
        {
            var rows = ParserTestHelpers.ParseAll<Person>("Name,Age,Count\nSmith\n");

            rows.Should().ContainSingle().Which.Success.Should().BeTrue();
            rows[0].Result.Count.Should().Be(0);
            rows[0].Fields.Should().ContainKey("Name").And.NotContainKey("Age");
        }

        [Fact]
        public void An_empty_required_non_nullable_field_reports_a_single_error()
        {
            var rows = ParserTestHelpers.ParseAll<RequiredNumber>("Value,Other\n,a\n");

            rows.Should().ContainSingle();
            rows[0].FieldErrors.Should().ContainSingle().Which.ErrorMessage.Should().Be("Value is required");
        }

        [Fact]
        public void An_empty_optional_field_skips_validators()
        {
            var rows = ParserTestHelpers.ParseAll<Constrained>("Colour,Size,Note\n,,n\nRed,5,\n");

            rows.Should().HaveCount(2);
            rows.Should().OnlyContain(r => r.Success);
            rows[0].Result.Colour.Should().BeEmpty();
            rows[0].Result.Size.Should().BeNull();
        }

        [Fact]
        public void A_value_above_the_maximum_reports_the_maximum()
        {
            var rows = ParserTestHelpers.ParseAll<Constrained>("Colour,Size\nRed,50\n");

            rows[0]
                .FieldErrors.Should()
                .ContainSingle()
                .Which.ErrorMessage.Should()
                .Be("Column Size cannot have a value greater than 10");
        }

        [Fact]
        public void A_value_that_fails_validation_is_not_converted()
        {
            var rows = ParserTestHelpers.ParseAll<Constrained>("Colour,Size\nPurple,3\n");

            rows[0].FieldErrors.Should().ContainSingle().Which.FieldName.Should().Be("Colour");
            rows[0].Result.Colour.Should().BeNull();
            rows[0].Result.Size.Should().Be(3);
        }

        public class Person
        {
            [RequiredField]
            public string Name { get; set; }

            public int Age { get; set; }

            public int Count { get; set; }
        }

        public class RequiredNumber
        {
            [RequiredField]
            public int Value { get; set; }

            public string Other { get; set; }
        }

        [Culture("")]
        public class Constrained
        {
            [AllowedValues("Red", "Green")]
            public string Colour { get; set; }

            [NumericValidator(minValue: 0, maxValue: 10)]
            public int? Size { get; set; }

            public string Note { get; set; }
        }
    }
}
