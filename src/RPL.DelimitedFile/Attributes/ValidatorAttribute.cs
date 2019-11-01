namespace RPL.DelimitedFileParser.Attributes
{
    using System;

    using RPL.DelimitedFileParser.Validation;

    /// <summary>
    /// A property level validator attribute 
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public abstract class ValidatorAttribute : Attribute
    {
        /// <summary>
        /// Creates the field validator that the attribute is configured for
        /// </summary>
        /// <returns>The created validator</returns>
        internal abstract IFieldValidator CreateValidator();
    }
}
