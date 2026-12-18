namespace DelimitedFileParser.Attributes
{
    using System;
    using DelimitedFileParser.Validation;

    /// <summary>
    /// A validator attribute that constrains the value of a field to a list of permitted values (compared case-insensitively)
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class AllowedValuesAttribute : ValidatorAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedValuesAttribute"/> class.
        /// </summary>
        /// <param name="allowedValues">The allowed values for the property</param>
        public AllowedValuesAttribute(params string[] allowedValues)
        {
            this.AllowedValues = allowedValues;
        }

        /// <summary>
        /// Gets the array of permitted values to be passed to the validator
        /// </summary>
        public string[] AllowedValues { get; }

        /// <inheritdoc />
        public override IFieldValidator CreateValidator()
        {
            return new AllowedValuesFieldValidator(this.AllowedValues);
        }
    }
}
