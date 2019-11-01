namespace RPL.DelimitedFileParser.FieldConverters
{
    using System;

    /// <summary>
    /// This interface is used by implementations to convert a parsed field into a strongly typed value
    /// </summary>
    internal interface IFieldConverter
    {
        /// <summary>
        /// Gets the type that the converter will convert the field to
        /// </summary>
        Type Type { get; }

        /// <summary>
        /// Converts an input field to a strongly typed value
        /// </summary>
        /// <param name="fieldValue">The field value, represented as a string</param>
        /// <returns>The converted value represented as a <see cref="ConversionResult"/></returns>
        ConversionResult ConvertField(string fieldValue);
    }
}
