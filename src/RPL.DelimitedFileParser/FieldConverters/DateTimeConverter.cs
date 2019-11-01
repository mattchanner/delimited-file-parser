namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;

    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// Represents a <see cref="IFieldConverter"/> used for parsing dates and date times of various formats, 
    /// leaning heavily on the framework for handling the actual parsing
    /// </summary>
    internal class DateTimeConverter : IFieldConverter
    {
        private readonly bool isNullable;

        /// <summary>
        /// Initializes a new instance of the <see cref="DateTimeConverter"/> class.
        /// </summary>
        /// <param name="isNullable">A value indicating whether the converter is mapping to a nullable type</param>
        /// <param name="format">The format to parse</param>
        /// <param name="displayFormat">The format to display when reporting issues</param>
        public DateTimeConverter(bool isNullable, string format, string displayFormat)
        {
            this.isNullable = isNullable;
            this.Format = format;
            this.DisplayFormat = displayFormat;
        }

        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => isNullable ? typeof(DateTime?) : typeof(DateTime);

        /// <summary>
        /// Gets the format to use when parsing dates
        /// </summary>
        public string Format { get; }

        /// <summary>
        /// Gets the format to display when reporting issues
        /// </summary>
        public string DisplayFormat { get; }

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            DateTime result;

            if (this.isNullable && string.IsNullOrEmpty(fieldValue))
                return ConversionResult.Ok(fieldValue, null);

            if (string.IsNullOrEmpty(this.Format))
            {
                if (DateTime.TryParse(fieldValue, CultureInfo.CurrentUICulture, DateTimeStyles.AssumeLocal, out result))
                {
                    return ConversionResult.Ok(fieldValue, result);
                }

                return ConversionResult.Fail(
                    fieldValue,
                    string.Format(SR.DateTime_Conversion_Failed_With_Standard_Format, fieldValue));
            }

            if (DateTime.TryParseExact(
                fieldValue,
                this.Format,
                CultureInfo.CurrentUICulture,
                DateTimeStyles.AssumeLocal,
                out result))
            {
                return ConversionResult.Ok(fieldValue, result);
            }

            string formatToShow = string.IsNullOrEmpty(this.DisplayFormat) ? this.Format : this.DisplayFormat;

            return ConversionResult.Fail(
                fieldValue,
                string.Format(SR.DateTime_Conversion_Failed_With_Custom_Format, formatToShow, fieldValue));
        }
    }
}
