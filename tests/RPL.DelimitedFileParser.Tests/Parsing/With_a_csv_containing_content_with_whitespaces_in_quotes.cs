namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.IO;
    using System.Reactive;
    using System.Text;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class CsvWithWhitespaceInQuotesTest
    {
        [TestMethod]
        public void With_a_csv_containing_content_with_whitespaces_in_quotes()
        {
            const string Csv = "Col1,Col2\n\' white space \',\' another \'\n";

            var parser = DelimitedInputBuilder.For<CsvData>().MapFromAttributes().Build();

            parser.RowParsed.Subscribe(
                Observer.Create<ParsedRowResult<CsvData>>(
                    r =>
                        {
                            r.Result.Col1.Should().Be(" white space ");
                            r.Result.Col2.Should().Be(" another ");
                        }));

            parser.ParseStream(new MemoryStream(Encoding.UTF8.GetBytes(Csv)));
        }

        internal class CsvData
        {
            public string Col1 { get; set; }

            public string Col2 { get; set; }
        }
    }
}