namespace RPL.DelimitedFileParser.Validation
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Properties;

    /// <summary>
    /// A field validator used for constraining a field value to a list of predefined values
    /// </summary>
    internal class AllowedValuesFieldValidator : IFieldValidator
    {
        /// <summary> The delimited list of allowed values, used for error reporting </summary>
        private readonly string allowedValuesString;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedValuesFieldValidator"/> class.
        /// </summary>
        /// <param name="allowedValues">The values to constrain the field to</param>
        public AllowedValuesFieldValidator(string[] allowedValues)
        {
            this.AllowedValues = allowedValues;
            this.allowedValuesString = this.AllowedValues.Aggregate((a, b) => $"{a}, {b}");
        }

        /// <summary>
        /// Gets the allowed values permitted for the field
        /// </summary>
        public string[] AllowedValues { get; }

        /// <inheritdoc cref="IFieldValidator.Validate"/>
        public bool Validate(string fieldValue, PropertyMapping property, ICollection<string> errorCollector)
        {
            if (!AllowedValues.Any(v => v.Equals(fieldValue, StringComparison.OrdinalIgnoreCase)))
            {
                errorCollector.Add(string.Format(SR.AllowedValues_Not_In_List, allowedValuesString));
                return false;
            }

            return true;
        }
    }
}
