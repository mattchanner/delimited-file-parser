namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;
    using System.Linq;

    /// <summary>
    /// A field converter for strings. Essentially a NoOp as no parsing or conversion is made on the source value
    /// </summary>
    public class StringConverter : IFieldConverter
    {
        /// <inheritdoc cref="IFieldConverter.Type" />>
        public Type Type => typeof(string);

        /// <inheritdoc cref="IFieldConverter.ConvertField" />>
        public ConversionResult ConvertField(string fieldValue)
        {
            return ConversionResult.Ok(fieldValue, fieldValue);
        }
    }
}