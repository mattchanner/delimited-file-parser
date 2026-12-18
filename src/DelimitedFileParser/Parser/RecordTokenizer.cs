namespace DelimitedFileParser.Parser
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// A single record (row) read from the input, before any mapping
    /// </summary>
    /// <param name="LineNumber">The 1-based line on which the record starts</param>
    /// <param name="Fields">The field values</param>
    internal sealed record TokenizedRecord(int LineNumber, string[] Fields)
    {
        /// <summary> Gets a value indicating whether every field in the record is empty </summary>
        public bool IsBlank => Array.TrueForAll(this.Fields, string.IsNullOrEmpty);
    }

    /// <summary>
    /// A push based state machine that splits characters into records following RFC 4180:
    /// <list type="bullet">
    /// <item>A field is quoted only if the quote character is its first non-whitespace character.</item>
    /// <item>Inside a quoted field, a doubled quote is a literal quote, and delimiters and line breaks are data.</item>
    /// <item>Unquoted fields are trimmed; quoted fields are not.</item>
    /// <item>Records end at CRLF, LF or CR.</item>
    /// </list>
    /// Characters are supplied in chunks with <see cref="Feed"/>, so the same tokenizer serves synchronous and
    /// asynchronous readers.
    /// </summary>
    internal sealed class RecordTokenizer
    {
        private readonly char delimiter;
        private readonly char? quote;
        private readonly StringBuilder field = new();
        private readonly List<string> fields = [];

        private State state = State.FieldStart;
        private bool fieldQuoted;
        private bool inRecord;
        private bool skipLineFeed;
        private bool previousWasCarriageReturn;
        private int line = 1;
        private int recordLine = 1;

        public RecordTokenizer(char delimiter, char? quote)
        {
            this.delimiter = delimiter;
            this.quote = quote;
        }

        private enum State
        {
            /// <summary> At the start of a field, before any non-whitespace character </summary>
            FieldStart,

            /// <summary> Inside an unquoted field </summary>
            Unquoted,

            /// <summary> Inside a quoted field </summary>
            Quoted,

            /// <summary> Saw a quote inside a quoted field: either an escaped quote or the closing quote </summary>
            QuoteInQuoted,

            /// <summary> After the closing quote of a quoted field, before the delimiter </summary>
            AfterQuoted,
        }

        /// <summary>
        /// Processes a chunk of characters, adding any completed records to <paramref name="output"/>
        /// </summary>
        public void Feed(ReadOnlySpan<char> chunk, Queue<TokenizedRecord> output)
        {
            foreach (char c in chunk)
            {
                if (this.skipLineFeed)
                {
                    this.skipLineFeed = false;

                    if (c == '\n')
                    {
                        this.previousWasCarriageReturn = false;
                        continue;
                    }
                }

                if (!this.inRecord)
                {
                    this.inRecord = true;
                    this.recordLine = this.line;
                }

                this.Process(c, output);
                this.CountLine(c);
            }
        }

        /// <summary>
        /// Signals the end of the input, adding the final record to <paramref name="output"/> if there is one
        /// </summary>
        /// <exception cref="DelimitedFileFormatException">The input ends inside a quoted field</exception>
        public void Complete(Queue<TokenizedRecord> output)
        {
            if (this.state == State.Quoted)
            {
                throw new DelimitedFileFormatException(
                    this.recordLine,
                    string.Format(CultureInfo.CurrentCulture, SR.Unterminated_Quoted_Field, this.recordLine)
                );
            }

            if (this.inRecord)
            {
                this.EndRecord(output);
            }
        }

        private void Process(char c, Queue<TokenizedRecord> output)
        {
            switch (this.state)
            {
                case State.FieldStart:
                    if (c == this.delimiter)
                    {
                        this.EndField();
                    }
                    else if (c is '\r' or '\n')
                    {
                        this.EndLine(c, output);
                    }
                    else if (c == this.quote)
                    {
                        this.fieldQuoted = true;
                        this.state = State.Quoted;
                    }
                    else if (!IsWhitespace(c))
                    {
                        this.field.Append(c);
                        this.state = State.Unquoted;
                    }

                    break;

                case State.Unquoted:
                    if (c == this.delimiter)
                    {
                        this.EndField();
                    }
                    else if (c is '\r' or '\n')
                    {
                        this.EndLine(c, output);
                    }
                    else
                    {
                        this.field.Append(c);
                    }

                    break;

                case State.Quoted:
                    if (c == this.quote)
                    {
                        this.state = State.QuoteInQuoted;
                    }
                    else
                    {
                        this.field.Append(c);
                    }

                    break;

                case State.QuoteInQuoted:
                    if (c == this.quote)
                    {
                        // Escaped quote
                        this.field.Append(c);
                        this.state = State.Quoted;
                    }
                    else
                    {
                        this.state = State.AfterQuoted;
                        this.Process(c, output);
                    }

                    break;

                case State.AfterQuoted:
                    if (c == this.delimiter)
                    {
                        this.EndField();
                    }
                    else if (c is '\r' or '\n')
                    {
                        this.EndLine(c, output);
                    }
                    else if (!IsWhitespace(c))
                    {
                        // Malformed input such as "abc"def: be lenient and keep the extra characters
                        this.field.Append(c);
                    }

                    break;
            }
        }

        private void EndField()
        {
            string value = this.field.ToString();
            this.fields.Add(this.fieldQuoted ? value : value.Trim());
            this.field.Clear();
            this.fieldQuoted = false;
            this.state = State.FieldStart;
        }

        private void EndLine(char c, Queue<TokenizedRecord> output)
        {
            this.EndRecord(output);
            this.skipLineFeed = c == '\r';
        }

        private void EndRecord(Queue<TokenizedRecord> output)
        {
            this.EndField();
            output.Enqueue(new TokenizedRecord(this.recordLine, this.fields.ToArray()));
            this.fields.Clear();
            this.inRecord = false;
        }

        private void CountLine(char c)
        {
            if (c == '\r' || (c == '\n' && !this.previousWasCarriageReturn))
            {
                this.line++;
            }

            this.previousWasCarriageReturn = c == '\r';
        }

        private bool IsWhitespace(char c) => c != this.delimiter && char.IsWhiteSpace(c);
    }
}
