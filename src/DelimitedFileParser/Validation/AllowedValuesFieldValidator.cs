namespace DelimitedFileParser.Validation
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A field validator used for constraining a field value to a list of predefined values
    /// </summary>
    internal sealed class AllowedValuesFieldValidator : IFieldValidator
    {
        /// <summary> The delimited list of allowed values, used for error reporting </summary>
        private readonly string allowedValuesString;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedValuesFieldValidator"/> class.
        /// </summary>
        /// <param name="allowedValues">The values to constrain the field to</param>
        public AllowedValuesFieldValidator(string[] allowedValues)
        {
            ArgumentNullException.ThrowIfNull(allowedValues);

            this.AllowedValues = allowedValues;
            this.allowedValuesString = string.Join(", ", allowedValues);
        }

        /// <summary>
        /// Gets the allowed values permitted for the field
        /// </summary>
        public string[] AllowedValues { get; }

        /// <inheritdoc />
        public bool Validate(string fieldValue, FieldValidationContext context, ICollection<string> errorCollector)
        {
            if (this.AllowedValues.Any(v => v.Equals(fieldValue, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            errorCollector.Add(
                string.Format(CultureInfo.CurrentCulture, SR.AllowedValues_Not_In_List, this.allowedValuesString)
            );
            return false;
        }
    }
}
