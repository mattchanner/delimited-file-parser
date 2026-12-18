namespace DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.IO;
    using DelimitedFileParser.Attributes;
    using FluentAssertions;
    using Xunit;

    public class ExampleExportTests
    {
        [Fact]
        public void With_an_exported_record_with_no_explicit_ordering()
        {
            ReadExport<ExportData>().Should().Be("Date,Name,Number\r\n");
        }

        [Fact]
        public void With_an_exported_record_with_explicit_ordering()
        {
            ReadExport<ExportDataOrdered>().Should().Be("Number,Date,Name\r\n");
        }

        [Fact]
        public void With_an_exported_record_containing_explicit_and_implicit_ordering()
        {
            ReadExport<Animal>().Should().Be("Name,Genus,Order,Sleep Total,Body Weight,Date Weighed\r\n");
        }

        [Fact]
        public void Column_names_containing_delimiters_or_quotes_are_quoted()
        {
            ParserTestHelpers
                .ParserFor<AwkwardNames>()
                .CreateExampleHeader()
                .Should()
                .Be("\"Size \"\"cm\"\"\",\"Weight, kg\"\r\n");
        }

        [Fact]
        public void The_example_header_can_be_parsed_by_the_same_parser()
        {
            var parser = ParserTestHelpers.ParserFor<AwkwardNames>();

            var rows = parser.Parse(new StringReader(parser.CreateExampleHeader() + "1,2\r\n"));

            rows.Should().ContainSingle().Which.Result.Size.Should().Be("1");
        }

        private static string ReadExport<T>()
            where T : class, new()
        {
            using var reader = new StreamReader(ParserTestHelpers.ParserFor<T>().CreateExampleFileStream());
            return reader.ReadToEnd();
        }

        public class ExportData
        {
            public string Name { get; set; }

            public int Number { get; set; }

            public DateTime Date { get; set; }
        }

        public class ExportDataOrdered
        {
            [ColumnOrder(3)]
            public string Name { get; set; }

            [ColumnOrder(0)]
            public int Number { get; set; }

            [ColumnOrder(1)]
            public DateTime Date { get; set; }
        }

        public class Animal
        {
            [RequiredField]
            [RegexValidator("^[A-Za-z ]+$", "Invalid animal name")]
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

        public class AwkwardNames
        {
            [ColumnName("Size \"cm\"")]
            [ColumnOrder(0)]
            public string Size { get; set; }

            [ColumnName("Weight, kg")]
            public string Weight { get; set; }
        }
    }
}
