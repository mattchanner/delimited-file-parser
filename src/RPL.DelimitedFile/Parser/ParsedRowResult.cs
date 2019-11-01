namespace RPL.DelimitedFileParser.Parser
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents the result of parsing a single row of data. Class instances contain the original data values that were read as 
    /// a map to the names of the properties on the type being mapped to, the created instance along with valid data mapped to the relevant
    /// properties, and a list of field errors in the case where a parse or data error occurred
    /// </summary>
    /// <typeparam name="T">The instance type that is being mapped to</typeparam>
    public class ParsedRowResult<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ParsedRowResult{T}"/> class
        /// </summary>
        /// <param name="lineNumber">The line number for this row</param>
        /// <param name="fields">The source fields that were parsed</param>
        /// <param name="result">The mapped instance (or partially mapped depending on the success of the parse operation)</param>
        /// <param name="fieldErrors">The field errors that were encountered</param>
        public ParsedRowResult(int lineNumber, IDictionary<string, string> fields, T result, IEnumerable<FieldError> fieldErrors)
        {
            Ensure.IsNotNull(fieldErrors, nameof(fieldErrors));

            this.Result = result;
            this.LineNumber = lineNumber;
            this.Fields = fields;
            this.FieldErrors = new List<FieldError>(fieldErrors);
            this.Success = this.FieldErrors.Count == 0;
        }

        /// <summary> Gets the line number for this row </summary>
        public int LineNumber { get; }

        /// <summary> Gets the mapping of field names to field values </summary>
        public IDictionary<string, string> Fields { get; }

        /// <summary> Gets a value indicating whether the result was a success or not </summary>
        public bool Success { get; }

        /// <summary> Gets the parsed result </summary>
        public T Result { get; }

        /// <summary> Gets the field errors encountered for this line of the file </summary>
        public IList<FieldError> FieldErrors { get; }
    }
}
