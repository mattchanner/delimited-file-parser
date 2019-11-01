namespace RPL.DelimitedFileParser.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.FieldConverters;
    using RPL.DelimitedFileParser.Validation;

    /// <summary>
    /// Delimited input builder extension method used for building up a file parser from attribute metadata. 
    /// </summary>
    public static class DelimitedInputBuilderFromAttributes
    {
        /// <summary> A dictionary containing the supported converters for fields </summary>
        private static readonly IDictionary<Type, IFieldConverter> ConverterMap;

        /// <summary>
        /// Initializes static members of the <see cref="DelimitedInputBuilderFromAttributes"/> class. 
        /// </summary>
        static DelimitedInputBuilderFromAttributes()
        {
            ConverterMap = new Dictionary<Type, IFieldConverter>();

            ConverterMap[typeof(bool)] = new BooleanConverter(false);
            ConverterMap[typeof(bool?)] = new BooleanConverter(true);
            ConverterMap[typeof(double)] = new DoubleConverter(false);
            ConverterMap[typeof(double?)] = new DoubleConverter(true);
            ConverterMap[typeof(string)] = new StringConverter();
            ConverterMap[typeof(int)] = new IntegerConverter(false);
            ConverterMap[typeof(int?)] = new IntegerConverter(true);
            ConverterMap[typeof(decimal)] = new DecimalConverter(false);
            ConverterMap[typeof(decimal?)] = new DecimalConverter(true);
            ConverterMap[typeof(Guid)] = new GuidConverter(false);
            ConverterMap[typeof(Guid?)] = new GuidConverter(true);

            // TODO <- specify culture specific formatter?
            ConverterMap[typeof(DateTime)] = new DateTimeConverter(false, null, null);
            ConverterMap[typeof(DateTime?)] = new DateTimeConverter(true, null, null);
        }

        /// <summary>
        /// Using the generic type parameter {T}, this method will generate the delimited file mappings based on the property
        /// definitions and associated attribute data
        /// </summary>
        /// <typeparam name="T">The record type to inspect</typeparam>
        /// <param name="builder">The builder to construct</param>
        /// <returns>The supplied builder for further method chaining</returns>
        public static DelimitedInputBuilder<T> MapFromAttributes<T>(this DelimitedInputBuilder<T> builder) where T : class, new()
        {
            Type recordType = typeof(T);

            // Look for the custom field delimiter, and set if present
            TryGetAttribute<FieldDelimiterAttribute>(recordType, delimiterAttr => builder.FieldDelimiter(delimiterAttr.Delimiter));

            // Find all read-write properties
            recordType.GetProperties()
                .Where(p => p.CanWrite && p.CanWrite)
                .ToList()
                .ForEach(property => AddProperty(property, builder));

            return builder;
        }

        /// <summary>
        /// Adds a property to the builder using its associated attribute data
        /// </summary>
        /// <typeparam name="T">The enclosing class definition</typeparam>
        /// <param name="property">The property to inspect</param>
        /// <param name="builder">The builder to add to</param>
        private static void AddProperty<T>(PropertyInfo property, DelimitedInputBuilder<T> builder)
            where T : class, new()
        {
            if (property.HasAttribute<IgnoreFieldAttribute>()) return;

            // Default the column name to the name of the property
            string columnName = property.Name;

            // Check for an override using the [ColumnName()] attribute and overwrite the default if found
            property.TryGetAttribute<ColumnNameAttribute>(attr => columnName = attr.Name);

            int? columnPosition = null;

            property.TryGetAttribute<ColumnOrderAttribute>(attr => columnPosition = attr.Position);

            // Check and store whether the property has a required attribute
            bool isRequired = property.HasAttribute<RequiredFieldAttribute>();

            // Look up a converter for the property type
            IFieldConverter converter = ConverterMap.ContainsKey(property.PropertyType) ? ConverterMap[property.PropertyType] : null;

            // Look for a custom field converter on the property and validate this against the property type
            property.TryGetAttribute<FieldConverterAttribute>(
                attr =>
                    {
                        string formatSpecifier = attr.Format;
                        ConversionType conversionType = attr.ConversionType;

                        switch (conversionType)
                        {
                            case ConversionType.Date:
                            case ConversionType.DateTime:

                                bool isNullableDateTime = property.PropertyType.IsNullable<DateTime>();
                                bool isDateTime = property.PropertyType == typeof(DateTime);

                                if (!(isDateTime || isNullableDateTime))
                                    throw new InvalidConversionTypeException(typeof(T), property.PropertyType, typeof(DateTime));

                                converter = new DateTimeConverter(isNullableDateTime, formatSpecifier, attr.DisplayFormat);
                                break;

                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    });

            if (converter == null)
                throw new UnsupportedPropertyTypeException(typeof(T), property.PropertyType);

            IEnumerable<IFieldValidator> validators = GetFieldValidators(property);

            builder.AddMapping(new PropertyMapping(columnName, isRequired, converter, property, validators, displayPosition: columnPosition ?? int.MaxValue));
        }

        /// <summary>
        /// Attempts to get an attribute of a given type from the property. If the attribute is found, the
        /// action is invoked
        /// </summary>
        /// <typeparam name="T">The attribute type to get</typeparam>
        /// <param name="property">The property to inspect</param>
        /// <param name="attributeFunc">The action to invoke if the property contains the requested attribute</param>
        private static void TryGetAttribute<T>(this ICustomAttributeProvider property, Action<T> attributeFunc)
            where T : Attribute
        {
            T attribute = property.GetCustomAttributes(typeof(T), false).Cast<T>().FirstOrDefault();

            if (attribute != null)
                attributeFunc(attribute);
        }

        /// <summary>
        /// Returns all field validators generated for the decorated attribute validators
        /// </summary>
        /// <param name="property">The property to inspect</param>
        /// <returns>A sequence of zero of more field validators</returns>
        private static IEnumerable<IFieldValidator> GetFieldValidators(PropertyInfo property)
        {
            return
                property.GetCustomAttributes()
                        .Where(c => c is ValidatorAttribute)
                        .Cast<ValidatorAttribute>()
                        .Select(c => c.CreateValidator());
        }

        /// <summary>
        /// Returns a value indicating whether the property has a given attribute
        /// </summary>
        /// <typeparam name="T">The attribute type to look for</typeparam>
        /// <param name="property">The property to inspect</param>
        /// <returns>A value indicating the presence of the attribute</returns>
        private static bool HasAttribute<T>(this ICustomAttributeProvider property) where T : Attribute
        {
            return property.GetCustomAttributes(typeof(T), false).Any();
        }

        /// <summary>
        /// Gets a value indicating whether the given type is a nullable type
        /// </summary>
        /// <typeparam name="T">The type to extend</typeparam>
        /// <param name="type">The type instance to evaluate</param>
        /// <returns>true if nullable, false if not</returns>
        private static bool IsNullable<T>(this Type type) where T : struct => type == typeof(T?);
    }
}