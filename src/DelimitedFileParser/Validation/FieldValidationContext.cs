namespace DelimitedFileParser.Validation
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Describes the field being validated by an <see cref="IFieldValidator"/>
    /// </summary>
    public sealed class FieldValidationContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldValidationContext"/> class
        /// </summary>
        /// <param name="columnName">The name of the column in the file</param>
        /// <param name="propertyName">The name of the property the column maps to</param>
        /// <param name="culture">The culture used for parsing</param>
        public FieldValidationContext(string columnName, string propertyName, CultureInfo culture)
        {
            ArgumentNullException.ThrowIfNull(columnName);
            ArgumentNullException.ThrowIfNull(propertyName);
            ArgumentNullException.ThrowIfNull(culture);

            this.ColumnName = columnName;
            this.PropertyName = propertyName;
            this.Culture = culture;
        }

        /// <summary> Gets the name of the column in the file </summary>
        public string ColumnName { get; }

        /// <summary> Gets the name of the property the column maps to </summary>
        public string PropertyName { get; }

        /// <summary> Gets the culture used for parsing </summary>
        public CultureInfo Culture { get; }
    }
}
