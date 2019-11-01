namespace RPL.DelimitedFileParser.Validation
{
    using System.Collections.Generic;

    using RPL.DelimitedFileParser.Builder;

    /// <summary>
    /// An interface for classes who can validate the value of a field against a property definition
    /// </summary>
    internal interface IFieldValidator
    {
        /// <summary>
        /// Validates the field value against the property definition and reports any errors by appending them to the collecting parameter
        /// </summary>
        /// <param name="fieldValue">The field value to validate</param>
        /// <param name="property">The property to validate against</param>
        /// <param name="errorCollector">The error collector</param>
        /// <returns>A value indicating the success of the validation operation</returns>
        bool Validate(string fieldValue, PropertyMapping property, ICollection<string> errorCollector);
    }
}
