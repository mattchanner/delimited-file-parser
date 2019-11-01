namespace RPL.DelimitedFileParser.Validation
{
    using System.Collections.Generic;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.FieldConverters;
    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// A field validator, used for validating numeric ranges
    /// </summary>
    internal class NumericFieldValidator : IFieldValidator
    {
        internal readonly decimal? MinValue;

        internal readonly decimal? MaxValue;

        /// <summary>
        /// Initializes a new instance of the <see cref="NumericFieldValidator"/> class.
        /// </summary>
        /// <param name="minValue">The minimum value to test against</param>
        /// <param name="maxValue">The maximum value to test against</param>
        public NumericFieldValidator(decimal? minValue, decimal? maxValue)
        {
            this.MinValue = minValue;
            this.MaxValue = maxValue;
        }

        /// <inheritdoc cref="IFieldValidator.Validate"/>
        public bool Validate(string fieldValue, PropertyMapping property, ICollection<string> errorCollector)
        {
            DecimalConverter decimalConverter = new DecimalConverter(true);
            var result = decimalConverter.ConvertField(fieldValue);

            bool valid = true;

            if (result.Success && result.Result != null)
            {
                decimal decimalValue = (decimal)result.Result;
                if (this.MinValue != null && decimalValue < this.MinValue)
                {
                    errorCollector.Add(string.Format(SR.Decimal_Value_Too_Small, property.ColumnName, this.MinValue));
                    valid = false;
                }

                if (this.MaxValue != null && decimalValue > this.MaxValue)
                {
                    errorCollector.Add(string.Format(SR.Decimal_Value_Too_Large, property.ColumnName, this.MinValue));
                    valid = false;
                }
            }

            return valid;
        }
    }
}
