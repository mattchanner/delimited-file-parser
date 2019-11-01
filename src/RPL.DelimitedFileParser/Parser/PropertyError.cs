namespace RPL.DelimitedFileParser.Parser
{
    /// <summary>
    /// Represents a single field error in the file
    /// </summary>
    public class FieldError
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldError"/> class.
        /// </summary>
        /// <param name="fieldName">The name of the field in the file</param>
        /// <param name="propertyName">The name of the property that maps onto this field</param>
        /// <param name="errorMessage">The error message for this field</param>
        public FieldError(string fieldName, string propertyName, string errorMessage)
        {
            this.FieldName = fieldName;
            this.PropertyName = propertyName;
            this.ErrorMessage = errorMessage;
        }

        /// <summary> Gets the name of the field in the file </summary>
        public string FieldName { get; }

        /// <summary> Gets the name of the property that maps onto this field </summary>
        public string PropertyName { get; }

        /// <summary> Gets the error message for this field </summary>
        public string ErrorMessage { get; }
    }
}
