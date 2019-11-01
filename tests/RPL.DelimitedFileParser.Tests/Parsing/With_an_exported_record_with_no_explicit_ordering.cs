namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.IO;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class ExampleExportTests
    {
        [TestMethod]
        public void With_an_exported_record_with_no_explicit_ordering()
        {
            IDelimitedFileParser<ExportData> parser = 
                DelimitedInputBuilder
                    .For<ExportData>()
                    .MapFromAttributes()
                    .Build();

            Stream export = parser.CreateExampleFileStream();
            StreamReader reader = new StreamReader(export);

            string contents = reader.ReadToEnd();

            contents.Should().NotBeNullOrEmpty();
            contents.Should().Be($"Date,Name,Number{Environment.NewLine}");
        }

        public class ExportData
        {
            public string Name { get; set; }

            public int Number { get; set; }

            public DateTime Date { get; set; }
        }

    }
}
