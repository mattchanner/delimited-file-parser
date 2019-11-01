namespace RPL.DelimitedFileParser
{
    using System;

    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// An exception that represents an unsupported property type on a record class
    /// </summary>
    public class UnsupportedPropertyTypeException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UnsupportedPropertyTypeException"/> class
        /// </summary>
        /// <param name="class">The containing class type definition</param>
        /// <param name="propertyType">The property type</param>
        public UnsupportedPropertyTypeException(Type @class, Type propertyType) : 
            base(string.Format(SR.Unsupported_Field_Type_Message, @class.Name, propertyType.Name))
        {
            this.Class = @class;
            this.PropertyType = propertyType;
        }

        /// <summary> Gets the type definition for the record containing the property with the unsupported type </summary>
        public Type Class { get; }

        /// <summary> Gets the unsupported property type </summary>
        public Type PropertyType { get; }
    }
}
