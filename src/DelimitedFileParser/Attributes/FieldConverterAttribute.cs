namespace DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// A property level attribute used to define a custom field converter for the decorated property
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class FieldConverterAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldConverterAttribute"/> class.
        /// </summary>
        /// <param name="conversionType">The conversion type to apply</param>
        /// <param name="format">The format to use for the conversion</param>
        public FieldConverterAttribute(ConversionType conversionType, string format)
            : this(conversionType, format, null) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="FieldConverterAttribute"/> class.
        /// </summary>
        /// <param name="conversionType">The conversion type to apply</param>
        /// <param name="format">The format to use for the conversion</param>
        /// <param name="displayFormat">The format to show in error messages when conversion fails</param>
        public FieldConverterAttribute(ConversionType conversionType, string format, string? displayFormat)
        {
            this.ConversionType = conversionType;
            this.Format = format;
            this.DisplayFormat = displayFormat;
        }

        /// <summary>
        /// Gets the format to show in error messages when conversion fails. Defaults to <see cref="Format"/>.
        /// </summary>
        public string? DisplayFormat { get; }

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
