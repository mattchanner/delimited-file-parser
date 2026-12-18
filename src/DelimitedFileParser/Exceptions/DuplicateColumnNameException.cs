namespace DelimitedFileParser
{
    using System;
    using System.Globalization;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// Raised when more than one property of a record type maps to the same column name (compared case-insensitively)
    /// </summary>
    public sealed class DuplicateColumnNameException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DuplicateColumnNameException"/> class
        /// </summary>
        /// <param name="class">The record type</param>
        /// <param name="columnName">The duplicated column name</param>
        public DuplicateColumnNameException(Type @class, string columnName)
            : base(string.Format(CultureInfo.CurrentCulture, SR.Duplicate_Column_Name, @class.FullName, columnName))
        {
            this.Class = @class;
            this.ColumnName = columnName;
        }

        /// <summary> Gets the record type </summary>
        public Type Class { get; }

        /// <summary> Gets the duplicated column name </summary>
        public string ColumnName { get; }
    }
}
