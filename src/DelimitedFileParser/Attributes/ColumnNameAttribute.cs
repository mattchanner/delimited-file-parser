namespace DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// A property level attribute used for mapping a record property to a column in a file
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnNameAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnNameAttribute"/> class.
        /// </summary>
        /// <param name="name">The name of the column in the file to map to</param>
        public ColumnNameAttribute(string name)
        {
            this.Name = name;
        }

        /// <summary>
        /// Gets the name of the column in the file to map to
        /// </summary>
        public string Name { get; }
    }
}
