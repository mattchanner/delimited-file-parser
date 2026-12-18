namespace DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A GUID converter, optionally restricted to a single format (N, D, B, P or X)
    /// </summary>
    internal sealed class GuidConverter(bool isNullable, string? format = null) : ValueTypeConverter<Guid>(isNullable)
    {
        /// <summary>
        /// Gets the custom format to use for parsing GUIDs, or null to accept any format
        /// </summary>
        public string? Format { get; } = format;

        /// <inheritdoc />
        protected override bool TryConvert(string value, CultureInfo culture, out Guid result) =>
            string.IsNullOrEmpty(this.Format)
                ? Guid.TryParse(value, out result)
                : Guid.TryParseExact(value, this.Format, out result);

        /// <inheritdoc />
        protected override string FormatError(string value) =>
            string.IsNullOrEmpty(this.Format)
                ? Message(SR.Guid_Conversion_Failed_Expected_Format, value)
                : Message(SR.Guid_Conversion_Failed_Custom_Format, this.Format, value);
    }
}
