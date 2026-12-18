namespace DelimitedFileParser.FieldConverters
{
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A field converter for doubles
    /// </summary>
    internal sealed class DoubleConverter(bool isNullable) : ValueTypeConverter<double>(isNullable)
    {
        /// <inheritdoc />
        protected override bool TryConvert(string value, CultureInfo culture, out double result) =>
            double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, culture, out result);

        /// <inheritdoc />
        protected override string FormatError(string value) => Message(SR.Double_Conversion_Failed, value);
    }
}
