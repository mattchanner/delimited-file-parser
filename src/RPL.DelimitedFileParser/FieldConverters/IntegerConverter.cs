namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;
    using System.Globalization;

    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// A field converter for integers
    /// </summary>
    internal class IntegerConverter : IFieldConverter
    {
        private readonly bool isNullable;

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegerConverter"/> class
        /// </summary>
        /// <param name="isNullable">A value indicating whether the converter is for nullable types</param>
        public IntegerConverter(bool isNullable)
        {
            this.isNullable = isNullable;
        }

        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => this.isNullable ? typeof(int?) : typeof(int);

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            int result;

            if (this.isNullable && string.IsNullOrEmpty(fieldValue))
                return ConversionResult.Ok(fieldValue, null);

            if (int.TryParse(
                fieldValue,
                NumberStyles.Integer,
                CultureInfo.CurrentUICulture,
                out result))
            {
                return ConversionResult.Ok(fieldValue, result);
            }

            return ConversionResult.Fail(fieldValue, string.Format(SR.Int32_Conversion_Failed, fieldValue));
        }
    }
}
