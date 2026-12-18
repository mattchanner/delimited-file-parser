namespace DelimitedFileParser.Tests.Parsing
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using DelimitedFileParser.Builder;
    using DelimitedFileParser.Parser;

    internal static class ParserTestHelpers
    {
        public static IDelimitedFileParser<T> ParserFor<T>()
            where T : class, new() => DelimitedInputBuilder.For<T>().MapFromAttributes().Build();

        public static List<ParsedRowResult<T>> ParseAll<T>(string csv)
            where T : class, new() => ParserFor<T>().Parse(ToStream(csv)).ToList();

        public static Stream ToStream(string text) => new MemoryStream(Encoding.UTF8.GetBytes(text));
    }
}
