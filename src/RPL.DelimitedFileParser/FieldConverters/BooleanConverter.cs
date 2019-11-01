namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;

    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// A boolean field converter
    /// </summary>
    public class BooleanConverter : IFieldConverter
    {
        private const string YesString = "Yes";

        private const string NoString = "No";

        private readonly bool isNullable;

        /// <summary>
        /// Initializes a new instance of the <see cref="BooleanConverter"/> class
        /// </summary>
        /// <param name="isNullable">A value indicating whether the converter is for nullable types</param>
        public BooleanConverter(bool isNullable)
        {
            this.isNullable = isNullable;
        }

        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => isNullable ? typeof(bool?) : typeof(bool);

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            bool result;

            if (isNullable && string.IsNullOrEmpty(fieldValue))
                return ConversionResult.Ok(fieldValue, null);

            fieldValue = fieldValue.Trim();

            // Test for True / False using standard parsing operations
            if (bool.TryParse(fieldValue, out result))
                return ConversionResult.Ok(fieldValue, result);

            // Special case: check for Yes/No
            if (YesString.Equals(fieldValue, StringComparison.OrdinalIgnoreCase))
                return ConversionResult.Ok(fieldValue, true);

            if (NoString.Equals(fieldValue, StringComparison.OrdinalIgnoreCase))
                return ConversionResult.Ok(fieldValue, false);

            return ConversionResult.Fail(fieldValue, string.Format(SR.Boolean_Conversion_Failed, fieldValue));
        }
    }
}
