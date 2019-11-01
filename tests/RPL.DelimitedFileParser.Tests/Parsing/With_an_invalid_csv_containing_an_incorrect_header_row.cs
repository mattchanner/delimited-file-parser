namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.IO;
    using System.Reactive;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using RPL.DelimitedFileParser.Builder;
    using RPL.DelimitedFileParser.Parser;

    [TestClass]
    public class InvalidHeaderRowParserTest
    {
        [TestMethod]
        public void With_an_invalid_csv_containing_an_incorrect_header_row()
        {
            IDelimitedFileParser<ExampleRecord> parser = 
                DelimitedInputBuilder
                    .For<ExampleRecord>()
                    .MapFromAttributes()
                    .Build();

            bool errorRaised = false;

            parser.RowParsed.Subscribe(
                Observer.Create<ParsedRowResult<ExampleRecord>>(
                    next => { },
                    error =>
                        {
                            error.Should().BeOfType<InvalidFileHeaderRowException>();
                            errorRaised = true;
                        }, 
                    () => { }));

            parser.ParseStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Invalid Header, Not Mapped")));

            errorRaised.Should().BeTrue();
        }

        public class ExampleRecord
        {
            public string Prop1 { get; set; }
        }
    }
}
