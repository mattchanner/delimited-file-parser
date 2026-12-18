namespace DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;

    /// <summary>
    /// A field converter for strings. No conversion is made on the source value.
    /// </summary>
    internal sealed class StringConverter : IFieldConverter
    {
        /// <inheritdoc />
        public Type Type => typeof(string);

        /// <inheritdoc />
        public ConversionResult ConvertField(string? fieldValue, CultureInfo? culture = null) =>
            ConversionResult.Ok(fieldValue, fieldValue);
    }
}
