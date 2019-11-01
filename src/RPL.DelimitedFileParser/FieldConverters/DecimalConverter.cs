namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;

    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// A decimal converter
    /// </summary>
    internal class DecimalConverter : IFieldConverter
    {
        private readonly bool isNullable;

        public DecimalConverter(bool isNullable)
        {
            this.isNullable = isNullable;
        }

        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => isNullable ? typeof(decimal?) : typeof(decimal);

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            decimal result;

            if (this.isNullable && string.IsNullOrEmpty(fieldValue))
                return ConversionResult.Ok(fieldValue, null);

            if (decimal.TryParse(
                fieldValue,
                NumberStyles.Float | NumberStyles.AllowCurrencySymbol,
                CultureInfo.CurrentUICulture,
                out result))
            {
                return ConversionResult.Ok(fieldValue, result);
            }

            return ConversionResult.Fail(fieldValue, string.Format(SR.Decimal_Conversion_Failed, fieldValue));
        }
    }
}
