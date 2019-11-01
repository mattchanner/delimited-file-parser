namespace RPL.DelimitedFileParser.Validation
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using RPL.DelimitedFileParser.Builder;

    /// <summary>
    /// A field validator using a regular expression as the means of validation
    /// </summary>
    internal class RegexFieldValidator : IFieldValidator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RegexFieldValidator"/> class
        /// </summary>
        /// <param name="regularExpression">The regular expression to use</param>
        /// <param name="errorMessage">The error message to report</param>
        public RegexFieldValidator(Regex regularExpression, string errorMessage)
        {
            Ensure.IsNotNull(regularExpression, nameof(regularExpression));
            Ensure.IsNotNull(errorMessage, nameof(errorMessage));

            this.RegularExpression = regularExpression;
            this.ErrorMessage = errorMessage;
        }

        /// <summary>
        /// Gets the regular expression used for validation
        /// </summary>
        public Regex RegularExpression { get; }

        /// <summary>
        /// Gets the message to report when validation fails
        /// </summary>
        public string ErrorMessage { get; }

        /// <inheritdoc cref="IFieldValidator.Validate" />>
        public bool Validate(string fieldValue, PropertyMapping property, ICollection<string> errorCollector)
        {
            if (!string.IsNullOrEmpty(fieldValue) && !this.RegularExpression.IsMatch(fieldValue))
            {
                errorCollector.Add(this.ErrorMessage);
                return false;
            }

            return true;
        }
    }
}
