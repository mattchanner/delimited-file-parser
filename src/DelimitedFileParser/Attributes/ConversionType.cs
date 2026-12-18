namespace DelimitedFileParser.Attributes
{
    /// <summary>
    /// The kind of custom conversion applied by a <see cref="FieldConverterAttribute"/>
    /// </summary>
    public enum ConversionType
    {
        /// <summary> Conversion from a field to a date. Any time component is discarded. </summary>
        Date,

        /// <summary> Conversion from a field to a date and time </summary>
        DateTime,

        /// <summary> Conversion from a field to a GUID using a format specifier (N, D, B, P or X) </summary>
        Guid,
    }
}
