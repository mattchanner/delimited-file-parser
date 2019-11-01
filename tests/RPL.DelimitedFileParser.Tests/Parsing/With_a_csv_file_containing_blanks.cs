namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.IO;
    using System.Reactive;
    using System.Reactive.Linq;
    using System.Text;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class CsvWithBlankEntriesTest
    {
        [TestMethod]
        public void With_a_csv_file_containing_blanks()
        {
            string csv = "A,B,C,D\n,,c,\n";

            var parser = DelimitedInputBuilder.For<Record>().MapFromAttributes().Build();
            parser.RowParsed.Subscribe(Observer.Create<ParsedRowResult<Record>>(result =>
                {
                    result.Result.A.Should().BeNullOrEmpty();
                    result.Result.B.Should().BeNullOrEmpty();
                    result.Result.C.Should().Be("c");
                    result.Result.D.Should().BeNullOrEmpty();
                }));
            parser.ParseStream(new MemoryStream(Encoding.UTF8.GetBytes(csv)));
        }

        internal class Record
        {
            public string A { get; set; }

            public string B { get; set; }

            public string C { get; set; }

            public string D { get; set; }
        }
    }
}
