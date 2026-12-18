namespace DelimitedFileParser.Attributes
{
    using System;
    using DelimitedFileParser.Validation;

    /// <summary>
    /// A field validator attribute to restrict a number to a valid range
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class NumericValidatorAttribute : ValidatorAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NumericValidatorAttribute"/> class.
        /// </summary>
        /// <param name="minValue">The minimum permitted value, or <see cref="double.NaN"/> for no minimum</param>
        /// <param name="maxValue">The maximum permitted value, or <see cref="double.NaN"/> for no maximum</param>
        public NumericValidatorAttribute(double minValue = double.NaN, double maxValue = double.NaN)
        {
            this.MinValue = double.IsNaN(minValue) ? null : (decimal)minValue;
            this.MaxValue = double.IsNaN(maxValue) ? null : (decimal)maxValue;
        }

        /// <summary>
        /// Gets the minimum value to test for
        /// </summary>
        public decimal? MinValue { get; }

        /// <summary>
        /// Gets the maximum value to test for
        /// </summary>
        public decimal? MaxValue { get; }

        /// <inheritdoc />
        public override IFieldValidator CreateValidator()
        {
            return new NumericFieldValidator(this.MinValue, this.MaxValue);
        }
    }
}
