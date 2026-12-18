namespace DelimitedFileParser.Attributes
{
    using System;
    using System.Text.RegularExpressions;
    using DelimitedFileParser.Validation;

    /// <summary>
    /// Represents a validation attribute that applies a regular expression to the field to ensure it meets
    /// the required format
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class RegexValidatorAttribute : ValidatorAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RegexValidatorAttribute"/> class
        /// </summary>
        /// <param name="pattern">The regular expression to apply</param>
        /// <param name="message">The message to report</param>
        public RegexValidatorAttribute(string pattern, string message)
        {
            this.Message = message;
            this.RegularExpression = new Regex(
                pattern,
                RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace
            );
        }

        /// <summary> Gets the regular expression </summary>
        public Regex RegularExpression { get; }

        /// <summary> Gets the message to report when the value does not match </summary>
        public string Message { get; }

        /// <inheritdoc />
        public override IFieldValidator CreateValidator()
        {
            return new RegexFieldValidator(this.RegularExpression, this.Message);
        }
    }
}
