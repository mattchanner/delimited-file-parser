namespace DelimitedFileParser
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Raised while parsing when the header row is missing or cannot be mapped to the record type
    /// </summary>
    public sealed class InvalidFileHeaderRowException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidFileHeaderRowException"/> class
        /// </summary>
        /// <param name="message">A description of the problem</param>
        /// <param name="missingRequiredColumns">Required columns that are absent from the header row</param>
        /// <param name="duplicateColumns">Mapped columns that appear more than once in the header row</param>
        public InvalidFileHeaderRowException(
            string message,
            IReadOnlyList<string>? missingRequiredColumns = null,
            IReadOnlyList<string>? duplicateColumns = null
        )
            : base(message)
        {
            this.MissingRequiredColumns = missingRequiredColumns ?? [];
            this.DuplicateColumns = duplicateColumns ?? [];
        }

        /// <summary> Gets the required columns that are absent from the header row </summary>
        public IReadOnlyList<string> MissingRequiredColumns { get; }

        /// <summary> Gets the mapped columns that appear more than once in the header row </summary>
        public IReadOnlyList<string> DuplicateColumns { get; }
    }
}
