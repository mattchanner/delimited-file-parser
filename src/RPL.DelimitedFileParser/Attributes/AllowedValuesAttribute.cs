namespace RPL.DelimitedFileParser.Attributes
{
    using RPL.DelimitedFileParser.Validation;

    /// <summary>
    /// A validator attribute that validates the value of a field is within a given range of values
    /// </summary>
    public class AllowedValuesAttribute : ValidatorAttribute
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

        /// <inheritdoc cref="ValidatorAttribute.CreateValidator"/>
        internal override IFieldValidator CreateValidator()
        {
            return new AllowedValuesFieldValidator(this.AllowedValues);
        }
    }
}
