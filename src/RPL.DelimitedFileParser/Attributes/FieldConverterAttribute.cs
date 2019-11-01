namespace RPL.DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// A property level attribute used to define a custom field converter for the decorated property
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class FieldConverterAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldConverterAttribute"/> class.
        /// </summary>
        /// <param name="conversionType">The conversion type to apply</param>
        /// <param name="format">The formatter to use for the conversion</param>
        public FieldConverterAttribute(ConversionType conversionType, string format) : this(conversionType, format, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldConverterAttribute"/> class.
        /// </summary>
        /// <param name="conversionType">The conversion type to apply</param>
        /// <param name="format">The formatter to use for the conversion</param>
        /// <param name="displayFormat">The format to display when formatting fails</param>
        public FieldConverterAttribute(ConversionType conversionType, string format, string displayFormat)
        {
            this.ConversionType = conversionType;
            this.Format = format;
            this.DisplayFormat = displayFormat;
        }
        
        /// <summary>
        /// Gets an error message to display for this field if conversion fails 
        /// </summary>
        public string DisplayFormat { get; }

        /// <summary>
        /// Gets the conversion type to apply
        /// </summary>
        public ConversionType ConversionType { get; }

        /// <summary>
        /// Gets the format to use for the conversion
        /// </summary>
        public string Format { get; }
    }
}
