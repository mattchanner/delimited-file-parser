namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;

    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// A GUID converter
    /// </summary>
    internal class GuidConverter : IFieldConverter
    {
        private readonly bool isNullable;

        /// <summary>
        /// Initializes a new instance of the <see cref="GuidConverter"/> class.
        /// </summary>
        /// <param name="isNullable">A value indicating whether the converter is for nullable types</param>
        public GuidConverter(bool isNullable)
        {
            this.isNullable = isNullable;
            this.Format = null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GuidConverter"/> class.
        /// </summary>
        /// <param name="isNullable">A value indicating whether the converter is for nullable types</param>
        /// <param name="format">The custom format to use</param>
        public GuidConverter(bool isNullable, string format)
        {
            this.isNullable = isNullable;
            this.Format = format;
        }

        /// <summary>
        /// Gets a custom format to use for parsing GUIDs
        /// </summary>
        public string Format { get; }

        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => this.isNullable ? typeof(Guid?) : typeof(Guid);

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            Guid parsedResult;

            if (this.isNullable && string.IsNullOrEmpty(fieldValue))
                return ConversionResult.Ok(fieldValue, null);

            if (string.IsNullOrEmpty(this.Format))
            {
                if (Guid.TryParse(fieldValue, out parsedResult))
                {
                    return ConversionResult.Ok(fieldValue, parsedResult);
                }

                return ConversionResult.Fail(fieldValue, string.Format(SR.Guid_Conversion_Failed_Expected_Format, fieldValue));
            }

            if (Guid.TryParseExact(fieldValue, this.Format, out parsedResult))
            {
                return ConversionResult.Ok(fieldValue, parsedResult);
            }

            return ConversionResult.Fail(fieldValue, string.Format(SR.Guid_Conversion_Failed_Custom_Format, this.Format, fieldValue));
        }
    }
}
