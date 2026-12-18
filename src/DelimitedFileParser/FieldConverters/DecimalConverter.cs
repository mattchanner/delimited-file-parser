namespace DelimitedFileParser.FieldConverters
{
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A field converter for decimals
    /// </summary>
    internal sealed class DecimalConverter(bool isNullable) : ValueTypeConverter<decimal>(isNullable)
    {
        /// <inheritdoc />
        protected override bool TryConvert(string value, CultureInfo culture, out decimal result) =>
            decimal.TryParse(
                value,
                NumberStyles.Float | NumberStyles.AllowThousands | NumberStyles.AllowCurrencySymbol,
                culture,
                out result
            );

        /// <inheritdoc />
        protected override string FormatError(string value) => Message(SR.Decimal_Conversion_Failed, value);
    }
}
