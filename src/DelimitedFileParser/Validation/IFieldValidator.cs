namespace DelimitedFileParser.Validation
{
    using System.Collections.Generic;

    /// <summary>
    /// Validates the raw text of a field before it is converted to the property type. Implement this interface,
    /// together with a <see cref="Attributes.ValidatorAttribute"/>, to add custom validation rules.
    /// </summary>
    /// <remarks>
    /// Validators are only invoked for non-empty field values. Empty values are handled by
    /// <see cref="Attributes.RequiredFieldAttribute"/>.
    /// </remarks>
    public interface IFieldValidator
    {
        /// <summary>
        /// Validates the field value and reports any errors by appending them to the error collector
        /// </summary>
        /// <param name="fieldValue">The (non-empty) field value to validate</param>
        /// <param name="context">Details of the column and property being validated</param>
        /// <param name="errorCollector">The collection to add error messages to</param>
        /// <returns><c>true</c> if the value is valid, otherwise <c>false</c></returns>
        bool Validate(string fieldValue, FieldValidationContext context, ICollection<string> errorCollector);
    }
}
