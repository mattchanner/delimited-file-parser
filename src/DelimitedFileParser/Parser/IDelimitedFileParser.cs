namespace DelimitedFileParser.Parser
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Threading;

    /// <summary>
    /// Parses delimited files into records of type <typeparamref name="T"/>. Implementations are immutable,
    /// so a parser may be reused and shared between threads.
    /// </summary>
    /// <remarks>
    /// Parsing is lazy: rows are read as the sequence is enumerated. The first row of the input must be a header row.
    /// Enumeration throws <see cref="InvalidFileHeaderRowException"/> if the header row is missing or does not
    /// match the record type, and <see cref="DelimitedFileFormatException"/> if a quoted field is never closed.
    /// Problems with individual values are reported per row in <see cref="ParsedRowResult{T}.FieldErrors"/>.
    /// </remarks>
    /// <typeparam name="T">The type of record the parser is for</typeparam>
    public interface IDelimitedFileParser<T>
        where T : class, new()
    {
        /// <summary>
        /// Parses the rows of the reader. The reader is not disposed.
        /// </summary>
        /// <param name="reader">The reader to parse</param>
        /// <returns>A lazily evaluated sequence of parsed rows</returns>
        IEnumerable<ParsedRowResult<T>> Parse(TextReader reader);

        /// <summary>
        /// Parses the rows of the stream. The stream is not disposed.
        /// </summary>
        /// <param name="stream">The stream to parse</param>
        /// <param name="encoding">The encoding to use if the stream has no byte order mark. Defaults to UTF-8.</param>
        /// <returns>A lazily evaluated sequence of parsed rows</returns>
        IEnumerable<ParsedRowResult<T>> Parse(Stream stream, Encoding? encoding = null);

        /// <summary>
        /// Asynchronously parses the rows of the reader. The reader is not disposed.
        /// </summary>
        /// <param name="reader">The reader to parse</param>
        /// <param name="cancellationToken">A token to cancel the operation</param>
        /// <returns>A lazily evaluated asynchronous sequence of parsed rows</returns>
        IAsyncEnumerable<ParsedRowResult<T>> ParseAsync(
            TextReader reader,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Asynchronously parses the rows of the stream. The stream is not disposed.
        /// </summary>
        /// <param name="stream">The stream to parse</param>
        /// <param name="encoding">The encoding to use if the stream has no byte order mark. Defaults to UTF-8.</param>
        /// <param name="cancellationToken">A token to cancel the operation</param>
        /// <returns>A lazily evaluated asynchronous sequence of parsed rows</returns>
        IAsyncEnumerable<ParsedRowResult<T>> ParseAsync(
            Stream stream,
            Encoding? encoding = null,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Creates the header row expected by this parser, in display order, terminated with CRLF
        /// </summary>
        /// <returns>The header row</returns>
        string CreateExampleHeader();

        /// <summary>
        /// Creates a UTF-8 stream containing an example file, consisting of the header row expected by this parser
        /// </summary>
        /// <returns>The stream, positioned at the start</returns>
        Stream CreateExampleFileStream();
    }
}
