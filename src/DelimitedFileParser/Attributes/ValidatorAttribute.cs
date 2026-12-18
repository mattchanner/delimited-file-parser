namespace DelimitedFileParser.Attributes
{
    using System;
    using DelimitedFileParser.Validation;

    /// <summary>
    /// Base class for property level validation attributes. Derive from this class to add custom validation rules.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public abstract class ValidatorAttribute : Attribute
    {
        /// <summary>
        /// Creates the field validator that the attribute is configured for
        /// </summary>
        /// <returns>The created validator</returns>
        public abstract IFieldValidator CreateValidator();
    }
}
