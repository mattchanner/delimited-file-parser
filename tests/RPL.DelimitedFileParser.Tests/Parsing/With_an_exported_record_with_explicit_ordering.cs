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
    public class ExampleExportWithOrderingTests
    {
        [TestMethod]
        public void With_an_exported_record_with_explicit_ordering()
        {
            IDelimitedFileParser<ExportDataOrdered> parser =
                DelimitedInputBuilder
                    .For<ExportDataOrdered>()
                    .MapFromAttributes()
                    .Build();

            Stream export = parser.CreateExampleFileStream();
            StreamReader reader = new StreamReader(export);
            string contents = reader.ReadToEnd();
            contents.Should().NotBeNullOrEmpty();

            contents.Should().Be($"Number,Date,Name{Environment.NewLine}");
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

    }
}
