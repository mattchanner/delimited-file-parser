namespace RPL.DelimitedFileParser.FieldConverters
{
    /// <summary>
    /// Represents the result of converting a field to a value
    /// </summary>
    public class ConversionResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversionResult"/> class.
        /// </summary>
        /// <param name="success">A success indicator</param>
        /// <param name="sourceValue">The source value</param>
        /// <param name="result">The result of the conversion (or null)</param>
        /// <param name="message">The error message if conversion failed (or null)</param>
        private ConversionResult(bool success, string sourceValue, object result, string message)
        {
            this.Result = result;
            this.Success = success;
            this.SourceValue = sourceValue;
            this.ErrorMessage = message;
        }

        /// <summary>
        /// Gets a value indicating whether the conversion was successful
        /// </summary>
        public bool Success { get; }

        /// <summary>
        /// Gets the source value used in the conversion
        /// </summary>
        public string SourceValue { get; }

        /// <summary>
        /// Gets the result of the conversion which may be null if success is false
        /// </summary>
        public object Result { get; }

        /// <summary>
        /// Gets an error message that explains why the conversion failed
        /// </summary>
        public string ErrorMessage { get; }

        /// <summary>
        /// Gets a value indicating whether the conversion was based on an empty source value
        /// </summary>
        public bool IsEmpty => string.IsNullOrEmpty(this.SourceValue);

        /// <summary>
        /// Generates a new, successful conversion result
        /// </summary>
        /// <param name="sourceValue">The source value that was converted</param>
        /// <param name="result">The result that the conversion represents</param>
        /// <returns>The created conversion result</returns>
        public static ConversionResult Ok(string sourceValue, object result)
        {
            return new ConversionResult(true, sourceValue, result, null);
        }

        /// <summary>
        /// Generates a new, unsuccessful conversion result
        /// </summary>
        /// <param name="sourceValue">The source value that failed to be converted</param>
        /// <param name="errorMessage">A message explaining why the conversion failed</param>
        /// <returns>The created conversion result</returns>
        public static ConversionResult Fail(string sourceValue, string errorMessage)
        {
            return new ConversionResult(false, sourceValue, null, errorMessage);
        }
    }
}
