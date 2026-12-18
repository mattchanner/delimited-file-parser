namespace DelimitedFileParser.Tests.Utilities
{
    using System.Globalization;
    using DelimitedFileParser.Validation;

    internal static class TestContexts
    {
        public static FieldValidationContext Validation() =>
            new("Dummy Column", "Property", CultureInfo.InvariantCulture);
    }
}
