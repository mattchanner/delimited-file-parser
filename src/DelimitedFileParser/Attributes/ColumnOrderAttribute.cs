namespace DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// An attribute used for influencing the order of a column within a delimited file. Note that this
    /// is only currently used for generating an example file and not for parsing input files which is done by
    /// mapping column headers to fields.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnOrderAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnOrderAttribute"/> class.
        /// </summary>
        /// <param name="position">The preferred column position </param>
        public ColumnOrderAttribute(int position)
        {
            this.Position = position;
        }

        /// <summary>
        /// Gets the preferred column position
        /// </summary>
        public int Position { get; }
    }
}
