namespace DelimitedFileParser.Parser
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Represents the result of parsing a single row of data: the raw field values keyed by property name,
    /// the created instance with all valid values applied, and any field errors
    /// </summary>
    /// <typeparam name="T">The instance type that is being mapped to</typeparam>
    public sealed class ParsedRowResult<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ParsedRowResult{T}"/> class
        /// </summary>
        /// <param name="lineNumber">The line on which this row starts</param>
        /// <param name="fields">The source fields that were parsed, keyed by property name</param>
        /// <param name="result">The mapped instance (or partially mapped if errors occurred)</param>
        /// <param name="fieldErrors">The field errors that were encountered</param>
        public ParsedRowResult(
            int lineNumber,
            IReadOnlyDictionary<string, string> fields,
            T result,
            IReadOnlyList<FieldError> fieldErrors
        )
        {
            ArgumentNullException.ThrowIfNull(fields);
            ArgumentNullException.ThrowIfNull(fieldErrors);

            this.LineNumber = lineNumber;
            this.Fields = fields;
            this.Result = result;
            this.FieldErrors = fieldErrors;
        }

        /// <summary> Gets the 1-based line on which this row starts (the header is line 1) </summary>
        public int LineNumber { get; }

        /// <summary> Gets the raw field values present in the row, keyed by property name </summary>
        public IReadOnlyDictionary<string, string> Fields { get; }

        /// <summary> Gets a value indicating whether the row was parsed without errors </summary>
        public bool Success => this.FieldErrors.Count == 0;

        /// <summary> Gets the parsed result </summary>
        public T Result { get; }

        /// <summary> Gets the field errors encountered for this row </summary>
        public IReadOnlyList<FieldError> FieldErrors { get; }
    }
}
