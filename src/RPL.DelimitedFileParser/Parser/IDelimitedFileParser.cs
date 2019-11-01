namespace RPL.DelimitedFileParser.Parser
{
    using System;
    using System.IO;

    /// <summary>
    /// This interface defines the behavior of a reactive delimited file parser.
    /// </summary>
    /// <typeparam name="T">The type of record the parser is for</typeparam>
    public interface IDelimitedFileParser<T> where T : class, new()
    {
        /// <summary>
        /// Gets an observable that can be subscribed to by multiple consumers to receive push notifications
        /// of parsed rows.
        /// </summary>
        IObservable<ParsedRowResult<T>> RowParsed { get; }

        /// <summary>
        /// Called to parse and consume the given input stream
        /// </summary>
        /// <param name="inputStream">The stream to process</param>
        void ParseStream(Stream inputStream);

        /// <summary>
        /// Based on the type mappings defined for this parser, this method will construct an example delimited file
        /// that contains all mapped headers
        /// </summary>
        /// <returns>The output stream that contains the example data</returns>
        Stream CreateExampleFileStream();
    }
}
