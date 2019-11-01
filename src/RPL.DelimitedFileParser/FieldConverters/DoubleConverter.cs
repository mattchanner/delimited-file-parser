namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;

    using RPL.DelimitedFileParser.Properties;

    public class DoubleConverter : IFieldConverter
    {
        private readonly bool isNullable;

        /// <summary>
        /// Initializes a new instance of the <see cref="DoubleConverter"/> class
        /// </summary>
        /// <param name="isNullable">A value indicating whether the converter is for nullable types</param>
        public DoubleConverter(bool isNullable)
        {
            this.isNullable = isNullable;
        }

        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => this.isNullable ? typeof(double?) : typeof(double);

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            double result;

            if (isNullable && string.IsNullOrEmpty(fieldValue))
                return ConversionResult.Ok(fieldValue, null);

            if (double.TryParse(
                fieldValue,
                NumberStyles.Float,
                CultureInfo.CurrentUICulture,
                out result))
            {
                return ConversionResult.Ok(fieldValue, result);
            }

            return ConversionResult.Fail(fieldValue, string.Format(SR.Double_Conversion_Failed, fieldValue));
        }
    }
}
