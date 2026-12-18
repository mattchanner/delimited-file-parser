namespace DelimitedFileParser.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using DelimitedFileParser.Attributes;
    using DelimitedFileParser.FieldConverters;
    using DelimitedFileParser.Validation;

    /// <summary>
    /// Delimited input builder extension method used for building up a file parser from attribute metadata.
    /// </summary>
    public static class DelimitedInputBuilderFromAttributes
    {
        /// <summary> The converters used for each supported property type </summary>
        private static readonly Dictionary<Type, IFieldConverter> ConverterMap = new()
        {
            [typeof(bool)] = new BooleanConverter(false),
            [typeof(bool?)] = new BooleanConverter(true),
            [typeof(double)] = new DoubleConverter(false),
            [typeof(double?)] = new DoubleConverter(true),
            [typeof(string)] = new StringConverter(),
            [typeof(int)] = new IntegerConverter(false),
            [typeof(int?)] = new IntegerConverter(true),
            [typeof(decimal)] = new DecimalConverter(false),
            [typeof(decimal?)] = new DecimalConverter(true),
            [typeof(Guid)] = new GuidConverter(false),
            [typeof(Guid?)] = new GuidConverter(true),
            [typeof(DateTime)] = new DateTimeConverter(false, null, null),
            [typeof(DateTime?)] = new DateTimeConverter(true, null, null),
        };

        /// <summary>
        /// Generates the column mappings for <typeparamref name="T"/> from its public read-write properties
        /// and their attributes, and applies any class level attributes (delimiter, quote character, culture).
        /// </summary>
        /// <typeparam name="T">The record type to inspect</typeparam>
        /// <param name="builder">The builder to configure</param>
        /// <returns>The supplied builder for further method chaining</returns>
        /// <exception cref="UnsupportedPropertyTypeException">A property has a type with no converter</exception>
        /// <exception cref="InvalidConversionTypeException">A field converter does not suit the property type</exception>
        public static DelimitedInputBuilder<T> MapFromAttributes<T>(this DelimitedInputBuilder<T> builder)
            where T : class, new()
        {
            ArgumentNullException.ThrowIfNull(builder);

            Type recordType = typeof(T);

            if (recordType.GetCustomAttribute<FieldDelimiterAttribute>() is { } delimiter)
            {
                builder.WithDelimiter(delimiter.Delimiter);
            }

            if (recordType.GetCustomAttribute<QuoteCharacterAttribute>() is { } quote)
            {
                builder.WithQuoteCharacter(quote.Quote);
            }

            if (recordType.GetCustomAttribute<CultureAttribute>() is { } culture)
            {
                builder.WithCulture(culture.Culture);
            }

            IEnumerable<PropertyInfo> properties = recordType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0);

            foreach (PropertyInfo property in properties)
            {
                AddProperty(property, builder);
            }

            return builder;
        }

        private static void AddProperty<T>(PropertyInfo property, DelimitedInputBuilder<T> builder)
            where T : class, new()
        {
            if (property.IsDefined(typeof(IgnoreFieldAttribute)))
            {
                return;
            }

            string columnName = property.GetCustomAttribute<ColumnNameAttribute>()?.Name ?? property.Name;
            int displayPosition = property.GetCustomAttribute<ColumnOrderAttribute>()?.Position ?? int.MaxValue;
            bool isRequired = property.IsDefined(typeof(RequiredFieldAttribute));

            IFieldConverter converter = property.GetCustomAttribute<FieldConverterAttribute>() is { } converterAttribute
                ? CreateCustomConverter<T>(property, converterAttribute)
                : ConverterMap.GetValueOrDefault(property.PropertyType)
                    ?? throw new UnsupportedPropertyTypeException(typeof(T), property.PropertyType);

            IEnumerable<IFieldValidator> validators = property
                .GetCustomAttributes<ValidatorAttribute>(inherit: true)
                .Select(attribute => attribute.CreateValidator());

            builder.AddMapping(
                new PropertyMapping(columnName, isRequired, converter, property, validators, displayPosition)
            );
        }

        private static IFieldConverter CreateCustomConverter<T>(
            PropertyInfo property,
            FieldConverterAttribute attribute
        )
        {
            Type propertyType = property.PropertyType;

            switch (attribute.ConversionType)
            {
                case ConversionType.Date:
                case ConversionType.DateTime:
                    EnsurePropertyType<T, DateTime>(propertyType);
                    return new DateTimeConverter(
                        propertyType == typeof(DateTime?),
                        attribute.Format,
                        attribute.DisplayFormat,
                        dateOnly: attribute.ConversionType == ConversionType.Date
                    );

                case ConversionType.Guid:
                    EnsurePropertyType<T, Guid>(propertyType);
                    return new GuidConverter(propertyType == typeof(Guid?), attribute.Format);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(attribute),
                        attribute.ConversionType,
                        "Unknown conversion type."
                    );
            }
        }

        private static void EnsurePropertyType<TRecord, TExpected>(Type propertyType)
            where TExpected : struct
        {
            if (propertyType != typeof(TExpected) && propertyType != typeof(TExpected?))
            {
                throw new InvalidConversionTypeException(typeof(TRecord), propertyType, typeof(TExpected));
            }
        }
    }
}
