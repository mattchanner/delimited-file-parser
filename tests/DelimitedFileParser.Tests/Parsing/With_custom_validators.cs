namespace DelimitedFileParser.Tests.Parsing
{
    using System.Collections.Generic;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.Validation;
    using FluentAssertions;
    using Xunit;

    public class CustomValidatorTests
    {
        [Fact]
        public void A_custom_validator_attribute_defined_outside_the_library_is_applied()
        {
            var rows = ParserTestHelpers.ParseAll<Animal>("Name\nCheetah\ncow\n");

            rows[0].Success.Should().BeTrue();
            rows[1]
                .FieldErrors.Should()
                .ContainSingle()
                .Which.ErrorMessage.Should()
                .Be("Name: cow should be in title case");
            rows[1].Result.Name.Should().BeNull();
        }

        public class Animal
        {
            [TitleCaseValidator]
            public string Name { get; set; }
        }

        public sealed class TitleCaseValidatorAttribute : ValidatorAttribute
        {
            public override IFieldValidator CreateValidator() => new TitleCaseValidator();

            private sealed class TitleCaseValidator : IFieldValidator
            {
                public bool Validate(
                    string fieldValue,
                    FieldValidationContext context,
                    ICollection<string> errorCollector
                )
                {
                    if (char.IsUpper(fieldValue[0]))
                    {
                        return true;
                    }

                    errorCollector.Add($"{context.ColumnName}: {fieldValue} should be in title case");
                    return false;
                }
            }
        }
    }
}
