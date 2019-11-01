namespace DelimitedFileParser.Tests.Utilities
{
    using DelimitedFileParser.Builder;
    using DelimitedFileParser.FieldConverters;

    internal static class PropertyUtilities
    {
        public static PropertyMapping DummyPropertyMap()
        {
            return new PropertyMapping(
                "Dummy Column", 
                false, 
                new StringConverter(), 
                typeof(DummyClass).GetProperty("Property"), 
                null);
        }

        class DummyClass
        {
            public string Property { get; set; }
        }
    }
}
