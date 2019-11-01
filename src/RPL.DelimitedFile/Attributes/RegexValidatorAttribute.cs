namespace RPL.DelimitedFileParser.Attributes
{
    using System;
    using System.Text.RegularExpressions;

    using RPL.DelimitedFileParser.Validation;

    /// <summary>
    /// Represents a validation attribute that applies a regular expression to the field to ensure it meets 
    /// the required format
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class RegexValidatorAttribute : ValidatorAttribute
    {
        /// <summary> The regular expression to apply </summary>
        private readonly Regex regex;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegexValidatorAttribute"/> class
        /// </summary>
        /// <param name="pattern">The regular expression to apply</param>
        /// <param name="message">The message to report</param>
        public RegexValidatorAttribute(string pattern, string message)
        {
            this.Message = message;
            this.regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
        }

        /// <summary> Gets the regular expression </summary>
        public Regex RegularExpression => this.regex;

        /// <summary> The message to report for this regular expression </summary>
        public string Message { get; }

        /// <inheritdoc cref="ValidatorAttribute.CreateValidator" />>
        internal override IFieldValidator CreateValidator()
        {
            return new RegexFieldValidator(this.regex, this.Message);
        }
    }
}
