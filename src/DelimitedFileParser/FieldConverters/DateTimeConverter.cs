namespace DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// Represents a <see cref="IFieldConverter"/> used for parsing dates and date times, either with the
    /// culture's standard formats or with an exact format string
    /// </summary>
    /// <param name="isNullable">A value indicating whether the converter is mapping to a nullable type</param>
    /// <param name="format">The exact format to parse, or null to use the culture's standard formats</param>
    /// <param name="displayFormat">The format to display when reporting issues</param>
    /// <param name="dateOnly">When true, any time component is discarded</param>
    internal sealed class DateTimeConverter(
        bool isNullable,
        string? format,
        string? displayFormat,
        bool dateOnly = false
    ) : ValueTypeConverter<DateTime>(isNullable)
    {
        /// <summary> Gets the format to use when parsing dates </summary>
        public string? Format { get; } = format;

        /// <summary> Gets the format to display when reporting issues </summary>
        public string? DisplayFormat { get; } = displayFormat;

        /// <summary> Gets a value indicating whether the time component is discarded </summary>
        public bool DateOnly { get; } = dateOnly;

        /// <inheritdoc />
        protected override bool TryConvert(string value, CultureInfo culture, out DateTime result)
        {
            bool parsed = string.IsNullOrEmpty(this.Format)
                ? DateTime.TryParse(value, culture, DateTimeStyles.AssumeLocal, out result)
                : DateTime.TryParseExact(value, this.Format, culture, DateTimeStyles.AssumeLocal, out result);

            if (parsed && this.DateOnly)
            {
                result = result.Date;
            }

            return parsed;
        }

        /// <inheritdoc />
        protected override string FormatError(string value) =>
            string.IsNullOrEmpty(this.Format)
                ? Message(SR.DateTime_Conversion_Failed_With_Standard_Format, value)
                : Message(SR.DateTime_Conversion_Failed_With_Custom_Format, this.DisplayFormat ?? this.Format, value);
    }
}
