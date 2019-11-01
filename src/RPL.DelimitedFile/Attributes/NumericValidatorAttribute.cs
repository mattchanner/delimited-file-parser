namespace RPL.DelimitedFileParser.Attributes
{
    using RPL.DelimitedFileParser.Validation;

    /// <summary>
    /// A field validator attribute to restrict a number to a valid range
    /// </summary>
    public class NumericValidatorAttribute : ValidatorAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NumericValidatorAttribute"/> class.
        /// </summary>
        /// <param name="minValue">The minimum value to use</param>
        /// <param name="maxValue">The maximum value to use</param>
        public NumericValidatorAttribute(double minValue = double.NaN, double maxValue = double.NaN)
        {
            this.MinValue = double.IsNaN(minValue) ? (decimal?)null : (decimal)minValue;
            this.MaxValue = double.IsNaN(maxValue) ? (decimal?)null : (decimal)maxValue;
        }

        /// <summary>
        /// Gets the minimum value to test for
        /// </summary>
        public decimal? MinValue { get; }

        /// <summary>
        /// Gets the maximum value to test for
        /// </summary>
        public decimal? MaxValue { get; }

        /// <summary>
        /// Creates the field validator used for applying the validation constraint
        /// </summary>
        /// <returns>The field validator to use for validation</returns>
        internal override IFieldValidator CreateValidator()
        {
            return new NumericFieldValidator(this.MinValue, this.MaxValue);
        }
    }
}
