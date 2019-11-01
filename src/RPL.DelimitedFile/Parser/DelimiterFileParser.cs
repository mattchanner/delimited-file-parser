namespace RPL.DelimitedFileParser.Parser
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reactive.Linq;
    using System.Reactive.Subjects;
    using System.Text;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFile.Properties;

    /// <summary>
    /// An internal implementation of the <see cref="DelimiterFileParser{T}"/>
    /// </summary>
    /// <typeparam name="T">The type the parser is for</typeparam>
    internal class DelimiterFileParser<T> : IDelimitedFileParser<T>
        where T : class, new()
    {
        /// <summary> End of File constant value </summary>
        private const int EoF = -1;

        /// <summary> The file delimiter to check for when parsing </summary>
        private readonly char delimiter;

        /// <summary> A dictionary of property mappings keyed by the lower case column name for the property </summary>
        private readonly IDictionary<string, PropertyMapping> mappings;

        /// <summary> A bus to push notifications to </summary>
        private readonly Subject<ParsedRowResult<T>> subject = new Subject<ParsedRowResult<T>>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DelimiterFileParser{T}"/> class
        /// </summary>
        /// <param name="delimiter">The file delimiter</param>
        /// <param name="mappings">The property mappings</param>
        internal DelimiterFileParser(char delimiter, IEnumerable<PropertyMapping> mappings)
        {
            this.delimiter = delimiter;
            this.mappings = mappings.ToDictionary(k => k.ColumnName.ToLowerInvariant(), v => v);
        }

        /// <summary>
        /// An observable to subscribe to in order to receive push notifications of each parsed row
        /// </summary>
        public IObservable<ParsedRowResult<T>> RowParsed => subject.AsObservable();

        /// <summary>
        /// Called to parse the given input stream
        /// </summary>
        /// <param name="inputStream">The stream to parse</param>
        public void ParseStream(Stream inputStream)
        {
            Ensure.IsNotNull(inputStream, nameof(inputStream));

            TextReader textReader = new StreamReader(inputStream);

            int lineNumber = 0;

            // Read the column headers and map them to the record properties.
            // This method returns false if one or more required properties remain unmapped after the process
            // or if no mappings at all were made
            if (!TrySetColumnPositionsFromHeaderRow(textReader))
            {
                // Report error
                this.subject.OnError(new InvalidFileHeaderRowException());

                // Terminate early
                this.subject.OnCompleted();
                return;
            }

            // Increment line number to move past the header row
            lineNumber++;

            List<FieldError> fieldErrors = new List<FieldError>();
            List<string> errorCollector = new List<string>();

            // Iterate over each line of the input stream and parse
            while (textReader.Peek() != EoF)
            {
                string[] fields = ReadLine(textReader);
                
                lineNumber++;

                // Skip blank lines
                if (fields == null || fields.All(string.IsNullOrEmpty))
                    continue;

                fieldErrors.Clear();

                // Initialize a new instance of the record type
                T instance = new T();

                IDictionary<string, string> mappedColumns = new Dictionary<string, string>();
                
                foreach (PropertyMapping mapping in this.mappings.Values)
                {
                    if (mapping.ColumnPosition.HasValue && mapping.ColumnPosition.Value > -1
                                                        && mapping.ColumnPosition.Value < fields.Length)
                    {
                        string fieldValue = fields[mapping.ColumnPosition.Value];

                        mappedColumns[mapping.Property.Name] = fieldValue;

                        // If no value is present for this field, then raise this as a field error for this line
                        if (string.IsNullOrEmpty(fieldValue) && mapping.IsRequired)
                        {
                            fieldErrors.Add(
                                new FieldError(
                                    mapping.ColumnName, 
                                    mapping.Property.Name, 
                                    string.Format(SR.Missing_Mandatory_Field, mapping.ColumnName)));
                        }

                        errorCollector.Clear();

                        // Apply the field to the property.  This will record any errors found that need to be projected up
                        // to field errors
                        mapping.ApplyTo(instance, fieldValue, errorCollector);

                        if (errorCollector.Count > 0)
                        {
                            fieldErrors.AddRange(
                                errorCollector.Select(
                                    error => new FieldError(mapping.ColumnName, mapping.Property.Name, error)));
                        }
                    }
                }

                // Push a notification for this row based on whether it was successful in processing or not
                this.subject.OnNext(new ParsedRowResult<T>(lineNumber, mappedColumns, instance, fieldErrors));
                fieldErrors.Clear();
            }

            this.subject.OnCompleted();
        }

        /// <inheritdoc cref="IDelimitedFileParser{T}.CreateExampleFileStream"/>>
        public Stream CreateExampleFileStream()
        {
            Stream outputStream = new MemoryStream();
            TextWriter writer = new StreamWriter(outputStream);

            var mappingValues = this.mappings.Values.OrderBy(m => m.DisplayPosition).ThenBy(m => m.ColumnName).ToList();

            for (int index = 0; index < mappingValues.Count; index++)
            {
                var mappingValue = mappingValues[index];
                writer.Write(mappingValue.ColumnName);
                if (index < mappingValues.Count - 1)
                    writer.Write(this.delimiter);
            }

            writer.Write(Environment.NewLine);
            writer.Flush();

            outputStream.Seek(0, SeekOrigin.Begin);

            return outputStream;
        }

        /// <summary>
        /// This method reads the current line of the file into a string array (based on the file delimiter)
        /// and then attempts to map these fields to column names associated to the property mappings.
        /// Once this is done, the method will validate the properties to ensure the column positions of each
        /// required property have been set to a valid column index.
        /// </summary>
        /// <param name="textReader">The reader to consume</param>
        /// <returns>A value indicating whether the minimum required properties have been mapped to columns in the file</returns>
        internal bool TrySetColumnPositionsFromHeaderRow(TextReader textReader)
        {
            string[] headers = ReadLine(textReader).Select(h => h.ToLowerInvariant()).ToArray();

            bool anyFieldMapped = false;

            for (int index = 0; index < headers.Length; index++)
            {
                if (this.mappings.ContainsKey(headers[index]))
                {
                    this.mappings[headers[index]].ColumnPosition = index;
                    anyFieldMapped = true;
                }
            }

            bool allRequiredFieldsMapped = this.mappings.Values.All(
                v => (v.IsRequired == false) || (v.IsRequired && v.ColumnPosition.HasValue && v.ColumnPosition.Value >= 0));

            return anyFieldMapped && allRequiredFieldsMapped;
        }
        
        /// <summary>
        /// This is the main method used for parsing a single line of a file into an array of strings.  The parser
        /// tokenizes the string based on the field delimiter, taking into account delimiters wrapped in quotation marks
        /// with support for both single and double quotes.
        /// The method will terminate when it reaches the end of the line, or the end of the file, which ever comes first.
        /// if a new line character is found, the method also checks and consumes a subsequent line feed.
        /// </summary>
        /// <param name="reader">The reader to read from</param>
        /// <returns>The string array of parsed fields</returns>
        private string[] ReadLine(TextReader reader)
        {
            bool lineEndingFound = false;
            
            StringBuilder buffer = new StringBuilder();
            List<string> fieldBuffer = new List<string>();

            do
            {
                int current = reader.Read();
                
                switch (current)
                {
                    case EoF:

                        // End of File detected
                        if (buffer.Length > 0)
                            fieldBuffer.Add(buffer.ToString().Trim());

                        lineEndingFound = true;
                        break;

                    case '\"':
                    case '\'':
                        {
                            string quotedText = ReadStringLiteral(reader, (char)current);
                            fieldBuffer.Add(quotedText);
                            if (reader.Peek() == delimiter)
                            {
                                reader.Read();
                            }
                            break;
                        }

                    case '\r':

                        char next = (char)reader.Peek();

                        // Peek next to see if there is a newline char, if so, consume it
                        if (next == '\n')
                            reader.Read();

                        lineEndingFound = true;
                        fieldBuffer.Add(buffer.ToString().Trim());
                        buffer.Clear();
                        break;

                    case '\n':

                        lineEndingFound = true;
                        fieldBuffer.Add(buffer.ToString().Trim());
                        buffer.Clear();
                        break;

                    default:

                        if (current == delimiter)
                        {
                            // Add new field token to the list
                            fieldBuffer.Add(buffer.ToString().Trim());

                            buffer.Clear();
                        }
                        else
                        {
                            buffer.Append((char)current);
                        }

                        break;
                }
            }
            while (lineEndingFound == false);

            return fieldBuffer.ToArray();
        }

        /// <summary>
        /// Reads a string literal by buffering all characters from the current position in the stream up until the first occurrence
        /// of the supplied quotation character. The method will terminate if it comes to an end of file marker
        /// </summary>
        /// <param name="reader">The reader to read from</param>
        /// <param name="startingQuote">The starting quote that triggered a call to this method</param>
        /// <returns>The parsed string literal</returns>
        private string ReadStringLiteral(TextReader reader, char startingQuote)
        {
            StringBuilder buffer = new StringBuilder();

            int current = reader.Read();

            while (current != EoF)
            {
                if (current == startingQuote)
                    break;

                buffer.Append((char)current);
                current = reader.Read();
            }

            // Note do not trim the contents of quoted strings to allow whitespace to be added in this case
            return buffer.ToString();
        }
    }
}
