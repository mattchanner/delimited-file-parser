namespace DelimitedFileParser.FieldConverters
{
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A field converter for 32 bit integers
    /// </summary>
    internal sealed class IntegerConverter(bool isNullable) : ValueTypeConverter<int>(isNullable)
    {
        /// <inheritdoc />
        protected override bool TryConvert(string value, CultureInfo culture, out int result) =>
            int.TryParse(value, NumberStyles.Integer | NumberStyles.AllowThousands, culture, out result);

        /// <inheritdoc />
        protected override string FormatError(string value) => Message(SR.Int32_Conversion_Failed, value);
    }
}
