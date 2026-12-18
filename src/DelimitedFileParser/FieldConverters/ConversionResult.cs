namespace DelimitedFileParser.FieldConverters
{
    /// <summary>
    /// Represents the result of converting a field to a value
    /// </summary>
    internal sealed class ConversionResult
    {
        private ConversionResult(bool success, string? sourceValue, object? result, string? message)
        {
            this.Result = result;
            this.Success = success;
            this.SourceValue = sourceValue;
            this.ErrorMessage = message;
        }

        /// <summary> Gets a value indicating whether the conversion was successful </summary>
        public bool Success { get; }

        /// <summary> Gets the source value used in the conversion </summary>
        public string? SourceValue { get; }

        /// <summary> Gets the result of the conversion, which is null if the conversion failed </summary>
        public object? Result { get; }

        /// <summary> Gets an error message that explains why the conversion failed </summary>
        public string? ErrorMessage { get; }

        /// <summary> Creates a successful conversion result </summary>
        public static ConversionResult Ok(string? sourceValue, object? result) => new(true, sourceValue, result, null);

        /// <summary> Creates an unsuccessful conversion result </summary>
        public static ConversionResult Fail(string? sourceValue, string errorMessage) =>
            new(false, sourceValue, null, errorMessage);
    }
}
