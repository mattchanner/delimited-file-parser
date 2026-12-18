namespace DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A boolean field converter accepting true/false and yes/no (case-insensitive)
    /// </summary>
    internal sealed class BooleanConverter(bool isNullable) : ValueTypeConverter<bool>(isNullable)
    {
        /// <inheritdoc />
        protected override bool TryConvert(string value, CultureInfo culture, out bool result)
        {
            if (bool.TryParse(value, out result))
            {
                return true;
            }

            if (value.Equals("Yes", StringComparison.OrdinalIgnoreCase))
            {
                result = true;
                return true;
            }

            if (value.Equals("No", StringComparison.OrdinalIgnoreCase))
            {
                result = false;
                return true;
            }

            return false;
        }

        /// <inheritdoc />
        protected override string FormatError(string value) => Message(SR.Boolean_Conversion_Failed, value);
    }
}
