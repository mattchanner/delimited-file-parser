namespace RPL.DelimitedFileParser.Tests.Utilities
{
    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.FieldConverters;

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
