namespace DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Base class for converters to value types. Handles empty values for nullable targets and trims
    /// the input before handing it to <see cref="TryConvert"/>.
    /// </summary>
    /// <typeparam name="TValue">The value type produced</typeparam>
    internal abstract class ValueTypeConverter<TValue> : IFieldConverter
        where TValue : struct
    {
        private readonly bool isNullable;

        protected ValueTypeConverter(bool isNullable)
        {
            this.isNullable = isNullable;
        }

        /// <inheritdoc />
        public Type Type => this.isNullable ? typeof(TValue?) : typeof(TValue);

        /// <inheritdoc />
        public ConversionResult ConvertField(string? fieldValue, CultureInfo? culture = null)
        {
            string trimmed = fieldValue?.Trim() ?? string.Empty;

            if (this.isNullable && trimmed.Length == 0)
            {
                return ConversionResult.Ok(fieldValue, null);
            }

            return this.TryConvert(trimmed, culture ?? CultureInfo.CurrentCulture, out TValue result)
                ? ConversionResult.Ok(fieldValue, result)
                : ConversionResult.Fail(fieldValue, this.FormatError(trimmed));
        }

        /// <summary> Attempts to convert the trimmed field value </summary>
        protected abstract bool TryConvert(string value, CultureInfo culture, out TValue result);

        /// <summary> Formats the error message reported when conversion fails </summary>
        protected abstract string FormatError(string value);

        /// <summary> Formats a resource string with the current culture </summary>
        protected static string Message(string resource, params object?[] args) =>
            string.Format(CultureInfo.CurrentCulture, resource, args);
    }
}
