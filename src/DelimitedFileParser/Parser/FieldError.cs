namespace DelimitedFileParser.Parser
{
    /// <summary>
    /// Represents a single field error in the file
    /// </summary>
    /// <param name="FieldName">The name of the column in the file</param>
    /// <param name="PropertyName">The name of the property that maps onto this column</param>
    /// <param name="ErrorMessage">The error message for this field</param>
    public sealed record FieldError(string FieldName, string PropertyName, string ErrorMessage);
}
