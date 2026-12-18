namespace DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// A class level attribute used for specifying the character used to quote fields. Defaults to a double quote.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class QuoteCharacterAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QuoteCharacterAttribute"/> class
        /// </summary>
        /// <param name="quote">The quote character to use for the record</param>
        public QuoteCharacterAttribute(char quote)
        {
            this.Quote = quote;
        }

        /// <summary>
        /// Gets the quote character to use when parsing
        /// </summary>
        public char Quote { get; }
    }
}
