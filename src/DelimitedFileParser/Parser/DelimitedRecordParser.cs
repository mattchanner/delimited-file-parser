namespace DelimitedFileParser.Parser
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using DelimitedFileParser.Builder;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// The default implementation of <see cref="IDelimitedFileParser{T}"/>
    /// </summary>
    /// <typeparam name="T">The type the parser is for</typeparam>
    internal sealed class DelimitedRecordParser<T> : IDelimitedFileParser<T>
        where T : class, new()
    {
        private const int BufferSize = 4096;

        private static readonly Encoding DefaultEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        private readonly char delimiter;
        private readonly char? quote;
        private readonly CultureInfo? culture;
        private readonly PropertyMapping[] mappings;

        /// <summary>
        /// Initializes a new instance of the <see cref="DelimitedRecordParser{T}"/> class
        /// </summary>
        /// <param name="delimiter">The field delimiter</param>
        /// <param name="quote">The quote character, or null to disable quoting</param>
        /// <param name="culture">The culture to parse with, or null to use the current culture</param>
        /// <param name="mappings">The property mappings</param>
        internal DelimitedRecordParser(
            char delimiter,
            char? quote,
            CultureInfo? culture,
            IEnumerable<PropertyMapping> mappings
        )
        {
            this.delimiter = delimiter;
            this.quote = quote;
            this.culture = culture;
            this.mappings = mappings.ToArray();
        }

        /// <inheritdoc />
        public IEnumerable<ParsedRowResult<T>> Parse(TextReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
            return this.ParseCore(reader);
        }

        /// <inheritdoc />
        public IEnumerable<ParsedRowResult<T>> Parse(Stream stream, Encoding? encoding = null)
        {
            ArgumentNullException.ThrowIfNull(stream);
            return this.ParseStreamCore(stream, encoding);
        }

        /// <inheritdoc />
        public IAsyncEnumerable<ParsedRowResult<T>> ParseAsync(
            TextReader reader,
            CancellationToken cancellationToken = default
        )
        {
            ArgumentNullException.ThrowIfNull(reader);
            return this.ParseCoreAsync(reader, cancellationToken);
        }

        /// <inheritdoc />
        public IAsyncEnumerable<ParsedRowResult<T>> ParseAsync(
            Stream stream,
            Encoding? encoding = null,
            CancellationToken cancellationToken = default
        )
        {
            ArgumentNullException.ThrowIfNull(stream);
            return this.ParseStreamCoreAsync(stream, encoding, cancellationToken);
        }

        /// <inheritdoc />
        public string CreateExampleHeader()
        {
            IEnumerable<string> columns = this
                .mappings.OrderBy(m => m.DisplayPosition)
                .ThenBy(m => m.ColumnName, StringComparer.Ordinal)
                .Select(m => this.QuoteIfNeeded(m.ColumnName));

            return string.Join(this.delimiter, columns) + "\r\n";
        }

        /// <inheritdoc />
        public Stream CreateExampleFileStream() =>
            new MemoryStream(DefaultEncoding.GetBytes(this.CreateExampleHeader()));

        private static StreamReader CreateReader(Stream stream, Encoding? encoding) =>
            new(
                stream,
                encoding ?? DefaultEncoding,
                detectEncodingFromByteOrderMarks: true,
                BufferSize,
                leaveOpen: true
            );

        // The reader is created when enumeration starts, not when Parse is called, so each enumeration gets its own
        private IEnumerable<ParsedRowResult<T>> ParseStreamCore(Stream stream, Encoding? encoding)
        {
            using StreamReader reader = CreateReader(stream, encoding);

            foreach (ParsedRowResult<T> row in this.ParseCore(reader))
            {
                yield return row;
            }
        }

        private async IAsyncEnumerable<ParsedRowResult<T>> ParseStreamCoreAsync(
            Stream stream,
            Encoding? encoding,
            [EnumeratorCancellation] CancellationToken cancellationToken
        )
        {
            using StreamReader reader = CreateReader(stream, encoding);

            await foreach (
                ParsedRowResult<T> row in this.ParseCoreAsync(reader, cancellationToken).ConfigureAwait(false)
            )
            {
                yield return row;
            }
        }

        private IEnumerable<ParsedRowResult<T>> ParseCore(TextReader reader)
        {
            var session = new ParseSession(this);
            char[] buffer = new char[BufferSize];
            int read;

            do
            {
                read = reader.Read(buffer, 0, buffer.Length);
                session.Feed(buffer.AsSpan(0, read), endOfInput: read == 0);

                while (session.TryGetNext(out ParsedRowResult<T>? row))
                {
                    yield return row;
                }
            } while (read > 0);
        }

        private async IAsyncEnumerable<ParsedRowResult<T>> ParseCoreAsync(
            TextReader reader,
            [EnumeratorCancellation] CancellationToken cancellationToken
        )
        {
            var session = new ParseSession(this);
            char[] buffer = new char[BufferSize];
            int read;

            do
            {
                read = await reader.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
                session.Feed(buffer.AsSpan(0, read), endOfInput: read == 0);

                while (session.TryGetNext(out ParsedRowResult<T>? row))
                {
                    yield return row;
                }
            } while (read > 0);
        }

        private string QuoteIfNeeded(string value)
        {
            if (this.quote is not char q || value.AsSpan().IndexOfAny([this.delimiter, q, '\r', '\n']) < 0)
            {
                return value;
            }

            string escaped = value.Replace(q.ToString(), new string(q, 2), StringComparison.Ordinal);
            return $"{q}{escaped}{q}";
        }

        /// <summary>
        /// The state of a single parse operation, kept separate from the parser so that the parser stays immutable
        /// </summary>
        private sealed class ParseSession
        {
            private readonly DelimitedRecordParser<T> parser;
            private readonly RecordTokenizer tokenizer;
            private readonly Queue<TokenizedRecord> records = new();
            private readonly CultureInfo culture;

            /// <summary> The column index of each mapping, or -1 if the column is absent. Null until the header is read. </summary>
            private int[]? columnPositions;

            public ParseSession(DelimitedRecordParser<T> parser)
            {
                this.parser = parser;
                this.tokenizer = new RecordTokenizer(parser.delimiter, parser.quote);
                this.culture = parser.culture ?? CultureInfo.CurrentCulture;
            }

            public void Feed(ReadOnlySpan<char> chunk, bool endOfInput)
            {
                if (endOfInput)
                {
                    this.tokenizer.Complete(this.records);

                    if (this.columnPositions == null && !this.records.Any(r => !r.IsBlank))
                    {
                        throw new InvalidFileHeaderRowException(SR.Header_Row_Missing);
                    }
                }
                else
                {
                    this.tokenizer.Feed(chunk, this.records);
                }
            }

            public bool TryGetNext([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ParsedRowResult<T>? row)
            {
                while (this.records.TryDequeue(out TokenizedRecord? record))
                {
                    if (record.IsBlank)
                    {
                        continue;
                    }

                    if (this.columnPositions == null)
                    {
                        this.columnPositions = this.MapHeader(record.Fields);
                        continue;
                    }

                    row = this.MapRow(record, this.columnPositions);
                    return true;
                }

                row = null;
                return false;
            }

            private int[] MapHeader(string[] headers)
            {
                PropertyMapping[] mappings = this.parser.mappings;
                int[] positions = Enumerable.Repeat(-1, mappings.Length).ToArray();
                var duplicates = new List<string>();

                for (int column = 0; column < headers.Length; column++)
                {
                    int index = Array.FindIndex(mappings, m =>
                        string.Equals(m.ColumnName, headers[column], StringComparison.OrdinalIgnoreCase)
                    );

                    if (index < 0)
                    {
                        continue;
                    }

                    if (positions[index] >= 0)
                    {
                        duplicates.Add(mappings[index].ColumnName);
                    }
                    else
                    {
                        positions[index] = column;
                    }
                }

                if (duplicates.Count > 0)
                {
                    throw new InvalidFileHeaderRowException(
                        Format(SR.Header_Row_Duplicate_Columns, string.Join(", ", duplicates)),
                        duplicateColumns: duplicates
                    );
                }

                List<string> missing = mappings
                    .Where((m, i) => m.IsRequired && positions[i] < 0)
                    .Select(m => m.ColumnName)
                    .ToList();

                if (missing.Count > 0)
                {
                    throw new InvalidFileHeaderRowException(
                        Format(SR.Header_Row_Missing_Required_Columns, string.Join(", ", missing)),
                        missingRequiredColumns: missing
                    );
                }

                if (positions.All(p => p < 0))
                {
                    throw new InvalidFileHeaderRowException(
                        Format(SR.Header_Row_No_Mapped_Columns, string.Join(", ", mappings.Select(m => m.ColumnName)))
                    );
                }

                return positions;
            }

            private ParsedRowResult<T> MapRow(TokenizedRecord record, int[] positions)
            {
                PropertyMapping[] mappings = this.parser.mappings;
                var instance = new T();
                var values = new Dictionary<string, string>(StringComparer.Ordinal);
                var errors = new List<FieldError>();

                for (int i = 0; i < mappings.Length; i++)
                {
                    PropertyMapping mapping = mappings[i];
                    int position = positions[i];

                    // The column is optional and absent from the file
                    if (position < 0)
                    {
                        continue;
                    }

                    // The row has fewer fields than the header
                    if (position >= record.Fields.Length)
                    {
                        if (mapping.IsRequired)
                        {
                            mapping.AddError(errors, Format(SR.Missing_Mandatory_Field, mapping.ColumnName));
                        }

                        continue;
                    }

                    string value = record.Fields[position];
                    values[mapping.Property.Name] = value;
                    mapping.ApplyTo(instance, value, this.culture, errors);
                }

                return new ParsedRowResult<T>(record.LineNumber, values, instance, errors);
            }

            private static string Format(string resource, object? argument) =>
                string.Format(CultureInfo.CurrentCulture, resource, argument);
        }
    }
}
