namespace DelimitedFileParser.Validation
{
    using System.Collections.Generic;
    using System.Globalization;
    using DelimitedFileParser.FieldConverters;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A field validator, used for validating numeric ranges
    /// </summary>
    internal sealed class NumericFieldValidator : IFieldValidator
    {
        private static readonly DecimalConverter Converter = new(isNullable: true);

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

        /// <summary> Gets the minimum permitted value </summary>
        public decimal? MinValue { get; }

        /// <summary> Gets the maximum permitted value </summary>
        public decimal? MaxValue { get; }

        /// <inheritdoc />
        public bool Validate(string fieldValue, FieldValidationContext context, ICollection<string> errorCollector)
        {
            ConversionResult result = Converter.ConvertField(fieldValue, context.Culture);

            // Values that are not numbers are reported by the property's converter, not here
            if (!result.Success || result.Result is not decimal value)
            {
                return true;
            }

            bool valid = true;

            if (value < this.MinValue)
            {
                errorCollector.Add(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        SR.Decimal_Value_Too_Small,
                        context.ColumnName,
                        this.MinValue
                    )
                );
                valid = false;
            }

            if (value > this.MaxValue)
            {
                errorCollector.Add(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        SR.Decimal_Value_Too_Large,
                        context.ColumnName,
                        this.MaxValue
                    )
                );
                valid = false;
            }

            return valid;
        }
    }
}
