namespace DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// A class level attribute used for specifying a delimiter for the file
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class FieldDelimiterAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldDelimiterAttribute"/> class
        /// </summary>
        /// <param name="delimiter">The field delimiter to use for the record</param>
        public FieldDelimiterAttribute(char delimiter)
        {
            this.Delimiter = delimiter;
        }

        /// <summary>
        /// Gets the field delimiter to use when parsing an input stream or file
        /// </summary>
        public char Delimiter { get; }
    }
}
