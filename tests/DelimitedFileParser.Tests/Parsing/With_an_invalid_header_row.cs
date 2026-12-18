namespace DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.Linq;
    using DelimitedFileParser.Attributes;
    using FluentAssertions;
    using Xunit;

    public class InvalidHeaderRowParserTest
    {
        [Fact]
        public void With_an_invalid_csv_containing_an_incorrect_header_row()
        {
            Action act = () => ParserTestHelpers.ParseAll<ExampleRecord>("Invalid Header, Not Mapped");

            act.Should().Throw<InvalidFileHeaderRowException>().WithMessage("*Prop1*");
        }

        [Fact]
        public void With_a_header_row_missing_a_required_column()
        {
            Action act = () => ParserTestHelpers.ParseAll<RequiredRecord>("Optional\n1\n");

            act.Should().Throw<InvalidFileHeaderRowException>().Which.MissingRequiredColumns.Should().Equal("Required");
        }

        [Fact]
        public void With_a_header_row_that_repeats_a_mapped_column()
        {
            Action act = () => ParserTestHelpers.ParseAll<ExampleRecord>("Prop1,prop1\na,b\n");

            act.Should().Throw<InvalidFileHeaderRowException>().Which.DuplicateColumns.Should().Equal("Prop1");
        }

        [Fact]
        public void With_empty_input()
        {
            Action act = () => ParserTestHelpers.ParseAll<ExampleRecord>(string.Empty);

            act.Should().Throw<InvalidFileHeaderRowException>();
        }

        [Fact]
        public void With_a_header_row_and_no_data_rows()
        {
            ParserTestHelpers.ParseAll<ExampleRecord>("Prop1\r\n").Should().BeEmpty();
        }

        [Fact]
        public void Errors_are_raised_lazily_when_enumerating()
        {
            var parser = ParserTestHelpers.ParserFor<ExampleRecord>();

            var sequence = parser.Parse(ParserTestHelpers.ToStream("Not Mapped"));

            Action act = () => sequence.First();
            act.Should().Throw<InvalidFileHeaderRowException>();
        }

        public class ExampleRecord
        {
            public string Prop1 { get; set; }
        }

        public class RequiredRecord
        {
            [RequiredField]
            public string Required { get; set; }

            public string Optional { get; set; }
        }
    }
}
