namespace DelimitedFileParser
{
    using System;
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// Raised when a <see cref="Attributes.FieldConverterAttribute"/> is applied to a property of an incompatible type
    /// </summary>
    public sealed class InvalidConversionTypeException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidConversionTypeException"/> class
        /// </summary>
        /// <param name="class">The enclosing class type</param>
        /// <param name="propertyType">The property type</param>
        /// <param name="expectedType">The expected type</param>
        public InvalidConversionTypeException(Type @class, Type propertyType, Type expectedType)
            : base(
                string.Format(
                    CultureInfo.CurrentCulture,
                    SR.Invalid_Property_Type_For_Custom_Field_Converter,
                    @class.FullName,
                    propertyType.FullName,
                    expectedType.FullName
                )
            )
        {
            this.Class = @class;
            this.PropertyType = propertyType;
            this.ExpectedType = expectedType;
        }

        /// <summary> Gets the enclosing class definition </summary>
        public Type Class { get; }

        /// <summary> Gets the property type </summary>
        public Type PropertyType { get; }

        /// <summary> Gets the expected type </summary>
        public Type ExpectedType { get; }
    }
}
