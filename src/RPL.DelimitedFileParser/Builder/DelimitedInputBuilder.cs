namespace RPL.DelimitedFileParser.Builder
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    using RPL.DelimitedFileParser.Parser;

    /// <summary>
    /// A builder used for constructing a parser
    /// </summary>
    public class DelimitedInputBuilder
    {
        /// <summary>
        /// Returns a new builder for the given type
        /// </summary>
        /// <typeparam name="TInput">The record type to build a parser for</typeparam>
        /// <returns>The builder instance</returns>
        public static DelimitedInputBuilder<TInput> For<TInput>() where TInput : class, new()
        {
            return new DelimitedInputBuilder<TInput>();
        }
    }

    /// <summary>
    /// A builder used for constructing a parser
    /// </summary>
    /// <typeparam name="T">The record type to build a parser for </typeparam>
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass", Justification = "Reviewed. Suppression is OK here.")]
    public class DelimitedInputBuilder<T> where T : class, new()
    {
        /// <summary> The field to property mapping </summary>
        private readonly IList<PropertyMapping> mappings;

        /// <summary> The default field delimiter to use when parsing </summary>
        private char fieldDelimiter = ',';

        /// <summary>
        /// Initializes a new instance of the <see cref="DelimitedInputBuilder{T}"/> class. 
        /// </summary>
        internal DelimitedInputBuilder()
        {
            mappings = new List<PropertyMapping>();
        }

        /// <summary> Gets the field delimiter to use when parsing </summary>
        internal char Delimiter => this.fieldDelimiter;

        /// <summary>
        /// Called to build a new <see cref="IDelimitedFileParser{T}"/> class from the current state of the builder
        /// </summary>
        /// <returns>The parser for the record type</returns>
        public IDelimitedFileParser<T> Build()
        {
            return new DelimiterFileParser<T>(this.fieldDelimiter, this.mappings);
        }

        /// <summary>
        /// Gets the mappings held internally. This is mainly use for testing purposes to verify the mappings have been
        /// created correctly
        /// </summary>
        /// <returns>The internal property mappings</returns>
        internal IList<PropertyMapping> Mappings()
        {
            return this.mappings.ToList();
        }

        /// <summary>
        /// Sets the field delimiter for the builder
        /// </summary>
        /// <param name="delimiter">The new delimiter to use</param>
        /// <returns>The builder</returns>
        internal DelimitedInputBuilder<T> FieldDelimiter(char delimiter)
        {
            this.fieldDelimiter = delimiter;
            return this;
        }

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
