namespace DelimitedFileParser.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using DelimitedFileParser.Parser;
    using DelimitedFileParser.Properties;

    /// <summary>
    /// Entry point for building a parser
    /// </summary>
    public static class DelimitedInputBuilder
    {
        /// <summary>
        /// Returns a new builder for the given type
        /// </summary>
        /// <typeparam name="TInput">The record type to build a parser for</typeparam>
        /// <returns>The builder instance</returns>
        public static DelimitedInputBuilder<TInput> For<TInput>()
            where TInput : class, new() => new();
    }

    /// <summary>
    /// A builder used for constructing a parser
    /// </summary>
    /// <typeparam name="T">The record type to build a parser for</typeparam>
    public sealed class DelimitedInputBuilder<T>
        where T : class, new()
    {
        private readonly List<PropertyMapping> mappings = [];

        internal DelimitedInputBuilder() { }

        /// <summary> Gets the field delimiter. Defaults to a comma. </summary>
        internal char Delimiter { get; private set; } = ',';

        /// <summary> Gets the quote character, or null when quoting is disabled. Defaults to a double quote. </summary>
        internal char? QuoteCharacter { get; private set; } = '"';

        /// <summary> Gets the culture used to parse values, or null to use the current culture at parse time </summary>
        internal CultureInfo? Culture { get; private set; }

        /// <summary>
        /// Sets the character that separates fields
        /// </summary>
        /// <param name="delimiter">The delimiter, e.g. ',' or '\t'</param>
        /// <returns>The builder</returns>
        public DelimitedInputBuilder<T> WithDelimiter(char delimiter)
        {
            this.Delimiter = delimiter;
            return this;
        }

        /// <summary>
        /// Sets the character used to quote fields that contain delimiters, quotes or line breaks.
        /// A quote inside a quoted field is escaped by doubling it.
        /// </summary>
        /// <param name="quote">The quote character, or null to disable quoting</param>
        /// <returns>The builder</returns>
        public DelimitedInputBuilder<T> WithQuoteCharacter(char? quote)
        {
            this.QuoteCharacter = quote;
            return this;
        }

        /// <summary>
        /// Sets the culture used to parse numbers and dates. When not set, <see cref="CultureInfo.CurrentCulture"/>
        /// is used at the time of parsing.
        /// </summary>
        /// <param name="culture">The culture</param>
        /// <returns>The builder</returns>
        public DelimitedInputBuilder<T> WithCulture(CultureInfo culture)
        {
            ArgumentNullException.ThrowIfNull(culture);
            this.Culture = culture;
            return this;
        }

        /// <summary>
        /// Builds a new <see cref="IDelimitedFileParser{T}"/> from the current state of the builder.
        /// The parser is immutable and may be reused and shared between threads.
        /// </summary>
        /// <returns>The parser for the record type</returns>
        /// <exception cref="InvalidOperationException">No mappings are defined, or the delimiter and quote are invalid</exception>
        /// <exception cref="DuplicateColumnNameException">Two properties map to the same column</exception>
        public IDelimitedFileParser<T> Build()
        {
            if (this.mappings.Count == 0)
            {
                throw new InvalidOperationException(
                    string.Format(CultureInfo.CurrentCulture, SR.No_Mappings_Defined, typeof(T).FullName)
                );
            }

            if (
                this.Delimiter is '\r' or '\n'
                || this.QuoteCharacter is '\r' or '\n'
                || this.QuoteCharacter == this.Delimiter
            )
            {
                throw new InvalidOperationException(SR.Invalid_Delimiter);
            }

            string? duplicate = this
                .mappings.GroupBy(m => m.ColumnName, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(g => g.Count() > 1)
                ?.Key;

            if (duplicate != null)
            {
                throw new DuplicateColumnNameException(typeof(T), duplicate);
            }

            return new DelimitedRecordParser<T>(this.Delimiter, this.QuoteCharacter, this.Culture, this.mappings);
        }

        /// <summary>
        /// Gets a copy of the mappings, for testing purposes
        /// </summary>
        /// <returns>The property mappings</returns>
        internal IList<PropertyMapping> Mappings() => this.mappings.ToList();

        /// <summary>
        /// Add a property mapping to the builder
        /// </summary>
        /// <param name="mapping">The mapping to add</param>
        /// <returns>The builder</returns>
        internal DelimitedInputBuilder<T> AddMapping(PropertyMapping mapping)
        {
            this.mappings.Add(mapping);
            return this;
        }
    }
}
