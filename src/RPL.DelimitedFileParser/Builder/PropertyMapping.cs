namespace RPL.DelimitedFileParser.Builder
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using RPL.DelimitedFileParser.FieldConverters;
    using RPL.DelimitedFileParser.Validation;

    /// <summary>
    /// Represents a definition of a record property and it's custom mapping to a delimited file
    /// </summary>
    internal class PropertyMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyMapping"/> class
        /// </summary>
        /// <param name="columnName">The name of the column in the file to map to</param>
        /// <param name="isRequired">A field indicating whether the property is required or not</param>
        /// <param name="converter">A converter to apply to generate the value of the property</param>
        /// <param name="property">The property definition that this mapping is for</param>
        /// <param name="validators">A sequence of field validators to apply for this property</param>
        /// <param name="columnPosition">The column position within the file that this property should be read from.  
        /// A null value means that the column position is currently unknown </param>
        /// <param name="displayPosition">The optional display position for the property when rendering the field in an example file</param>
        public PropertyMapping(
            string columnName, 
            bool isRequired, 
            IFieldConverter converter, 
            PropertyInfo property, 
            IEnumerable<IFieldValidator> validators,
            int? columnPosition = null,
            int? displayPosition = null)
        {
            Ensure.IsNotNullOfEmpty(columnName, nameof(columnName));
            Ensure.IsNotNull(converter, nameof(converter));
            Ensure.IsNotNull(property, nameof(property));

            this.ColumnName = columnName;
            this.IsRequired = isRequired;
            this.Converter = converter;
            this.Property = property;
            this.ColumnPosition = columnPosition;
            this.DisplayPosition = displayPosition;
            this.Validators = validators != null ? new List<IFieldValidator>(validators) : new List<IFieldValidator>();
        }

        /// <summary> Gets or sets the column position within the file for this property </summary>
        public int? ColumnPosition { get; set; }

        /// <summary> Gets the optional display position for the property when rendering the field in an example file </summary>
        public int? DisplayPosition { get; }

        /// <summary> Gets the property definition that this mapping is for </summary>
        public PropertyInfo Property { get; }

        /// <summary> Gets the name of the column in the file that this property is mapped to </summary>
        public string ColumnName { get; }

        /// <summary> Gets a value indicating whether this property if required </summary>
        public bool IsRequired { get; }

        /// <summary> Gets the converter to use for this property </summary>
        public IFieldConverter Converter { get; }

        /// <summary> Gets the field validators to apply to this property </summary>
        public List<IFieldValidator> Validators { get; }

        /// <summary>
        /// Parses the field value using the configured converter and sets the value on the instance using the configured property information
        /// </summary>
        /// <param name="instance">The instance to apply to</param>
        /// <param name="fieldValue">The field value to apply</param>
        /// <param name="errorCollector">If the field cannot be converted to the mapped type using the converter, 
        /// the method will append any error details to the error collector</param>
        public void ApplyTo(object instance, string fieldValue, ICollection<string> errorCollector)
        {
            if (this.Validators.All(validator => validator.Validate(fieldValue, this, errorCollector)))
            {
                ConversionResult conversionResult = this.Converter.ConvertField(fieldValue);

                if (conversionResult.Success)
                {
                    this.Property.SetMethod.Invoke(instance, new[] { conversionResult.Result });
                }
                else
                {
                    errorCollector.Add(conversionResult.ErrorMessage);
                }
            }
        }
    }
}
