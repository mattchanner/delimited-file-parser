namespace DelimitedFileParser.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using DelimitedFileParser.FieldConverters;
    using DelimitedFileParser.Parser;
    using DelimitedFileParser.Properties;
    using DelimitedFileParser.Validation;

    /// <summary>
    /// Represents a definition of a record property and its mapping to a column in a delimited file.
    /// Instances are immutable and may be shared between concurrent parse operations.
    /// </summary>
    internal sealed class PropertyMapping
    {
        private readonly Action<object, object?> setter;

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyMapping"/> class
        /// </summary>
        /// <param name="columnName">The name of the column in the file to map to</param>
        /// <param name="isRequired">A value indicating whether the property is required</param>
        /// <param name="converter">A converter to apply to generate the value of the property</param>
        /// <param name="property">The property definition that this mapping is for</param>
        /// <param name="validators">The field validators to apply for this property</param>
        /// <param name="displayPosition">The display position for the column when generating an example file</param>
        public PropertyMapping(
            string columnName,
            bool isRequired,
            IFieldConverter converter,
            PropertyInfo property,
            IEnumerable<IFieldValidator>? validators,
            int displayPosition = int.MaxValue
        )
        {
            ArgumentException.ThrowIfNullOrEmpty(columnName);
            ArgumentNullException.ThrowIfNull(converter);
            ArgumentNullException.ThrowIfNull(property);

            this.ColumnName = columnName;
            this.IsRequired = isRequired;
            this.Converter = converter;
            this.Property = property;
            this.DisplayPosition = displayPosition;
            this.Validators = validators?.ToList() ?? [];
            this.setter = CompileSetter(property);
        }

        /// <summary> Gets the display position for the column when generating an example file </summary>
        public int DisplayPosition { get; }

        /// <summary> Gets the property definition that this mapping is for </summary>
        public PropertyInfo Property { get; }

        /// <summary> Gets the name of the column in the file that this property is mapped to </summary>
        public string ColumnName { get; }

        /// <summary> Gets a value indicating whether this property is required </summary>
        public bool IsRequired { get; }

        /// <summary> Gets the converter to use for this property </summary>
        public IFieldConverter Converter { get; }

        /// <summary> Gets the field validators to apply to this property </summary>
        public IReadOnlyList<IFieldValidator> Validators { get; }

        /// <summary>
        /// Validates and converts the field value and, if successful, sets the property on the instance.
        /// Errors are appended to <paramref name="errors"/>.
        /// </summary>
        /// <param name="instance">The instance to apply to</param>
        /// <param name="fieldValue">The field value to apply</param>
        /// <param name="culture">The culture to parse with</param>
        /// <param name="errors">The collection to append errors to</param>
        public void ApplyTo(object instance, string fieldValue, CultureInfo culture, ICollection<FieldError> errors)
        {
            if (fieldValue.Length == 0)
            {
                if (this.IsRequired)
                {
                    this.AddError(
                        errors,
                        string.Format(CultureInfo.CurrentCulture, SR.Missing_Mandatory_Field, this.ColumnName)
                    );
                    return;
                }
            }
            else if (this.Validators.Count > 0)
            {
                var context = new FieldValidationContext(this.ColumnName, this.Property.Name, culture);
                var messages = new List<string>();
                bool valid = true;

                foreach (IFieldValidator validator in this.Validators)
                {
                    valid &= validator.Validate(fieldValue, context, messages);
                }

                foreach (string message in messages)
                {
                    this.AddError(errors, message);
                }

                if (!valid)
                {
                    return;
                }
            }

            ConversionResult result = this.Converter.ConvertField(fieldValue, culture);

            if (result.Success)
            {
                this.setter(instance, result.Result);
            }
            else
            {
                this.AddError(errors, result.ErrorMessage ?? string.Empty);
            }
        }

        /// <summary> Records an error for this property </summary>
        internal void AddError(ICollection<FieldError> errors, string message) =>
            errors.Add(new FieldError(this.ColumnName, this.Property.Name, message));

        private static Action<object, object?> CompileSetter(PropertyInfo property)
        {
            ParameterExpression target = Expression.Parameter(typeof(object), "target");
            ParameterExpression value = Expression.Parameter(typeof(object), "value");

            BinaryExpression assign = Expression.Assign(
                Expression.Property(Expression.Convert(target, property.DeclaringType!), property),
                Expression.Convert(value, property.PropertyType)
            );

            return Expression.Lambda<Action<object, object?>>(assign, target, value).Compile();
        }
    }
}
