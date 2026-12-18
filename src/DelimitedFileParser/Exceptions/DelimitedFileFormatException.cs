namespace DelimitedFileParser
{
    using System;

    /// <summary>
    /// Raised while parsing when the input is malformed in a way that prevents further reading,
    /// such as a quoted field that is never closed
    /// </summary>
    public sealed class DelimitedFileFormatException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DelimitedFileFormatException"/> class
        /// </summary>
        /// <param name="lineNumber">The line on which the malformed record starts</param>
        /// <param name="message">A description of the problem</param>
        public DelimitedFileFormatException(int lineNumber, string message)
            : base(message)
        {
            this.LineNumber = lineNumber;
        }

        /// <summary> Gets the line on which the malformed record starts </summary>
        public int LineNumber { get; }
    }
}
