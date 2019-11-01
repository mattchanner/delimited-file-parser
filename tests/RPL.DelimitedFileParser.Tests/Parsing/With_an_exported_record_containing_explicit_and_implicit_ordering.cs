namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.IO;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Attributes;
    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class ImplicitAndExplicitExportTest
    {
        [TestMethod]
        public void With_an_exported_record_containing_explicit_and_implicit_ordering()
        {
            IDelimitedFileParser<Primate> parser =
                DelimitedInputBuilder
                    .For<Primate>()
                    .MapFromAttributes()
                    .Build();

            Stream export = parser.CreateExampleFileStream();
            StreamReader reader = new StreamReader(export);

            string contents = reader.ReadToEnd();

            contents.Should().NotBeNullOrEmpty();
            contents.Should().Be($"Name,Genus,Order,Sleep Total,Body Weight,Date Weighed{Environment.NewLine}");
        }

        public class Primate
        {
            [RequiredField]
            [RegexValidator("[A-z]*", "Invalid primate name")]
            [ColumnOrder(0)]
            public string Name { get; set; }

            [RequiredField]
            [ColumnOrder(1)]
            public string Genus { get; set; }

            [RequiredField]
            [ColumnOrder(2)]
            public string Order { get; set; }

            [ColumnName("Sleep Total")]
            [ColumnOrder(3)]
            public decimal? SleepTotal { get; set; }

            [ColumnName("Body Weight")]
            [NumericValidator(minValue: 0.0)]
            public decimal? BodyWeight { get; set; }

            [ColumnName("Date Weighed")]
            [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
            public DateTime? WeighDate { get; set; }
        }

    }
}
