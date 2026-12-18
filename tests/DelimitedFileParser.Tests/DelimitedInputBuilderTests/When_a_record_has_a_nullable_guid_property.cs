namespace DelimitedFileParser.Tests.DelimitedInputBuilderTests
{
    using System;
    using DelimitedFileParser.Builder;
    using FluentAssertions;
    using Xunit;

    public class NullableGuidConverterTest
    {
        [Fact]
        public void When_a_record_has_a_nullable_guid_property()
        {
            DelimitedInputBuilder<Record> builder = DelimitedInputBuilder.For<Record>().MapFromAttributes();

            var mappings = builder.Mappings();

            mappings.Count.Should().Be(1);
            mappings[0].Converter.Type.Should().Be(typeof(Guid?));
        }

        public class Record
        {
            public Guid? Property { get; set; }
        }
    }
}
