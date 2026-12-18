namespace DelimitedFileParser.Tests.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;
    using DelimitedFileParser.Parser;
    using FluentAssertions;
    using Xunit;

    public class AsyncParsingTests
    {
        [Fact]
        public async Task ParseAsync_returns_the_same_rows_as_Parse()
        {
            const string Csv = "Name,Value\n\"a, b\",1\nc,2\n";
            var parser = ParserTestHelpers.ParserFor<Record>();

            var rows = new List<ParsedRowResult<Record>>();
            await foreach (
                var row in parser.ParseAsync(
                    ParserTestHelpers.ToStream(Csv),
                    cancellationToken: TestContext.Current.CancellationToken
                )
            )
            {
                rows.Add(row);
            }

            rows.Should().BeEquivalentTo(parser.Parse(ParserTestHelpers.ToStream(Csv)));
            rows.Should().HaveCount(2);
        }

        [Fact]
        public async Task ParseAsync_honours_cancellation()
        {
            var parser = ParserTestHelpers.ParserFor<Record>();
            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            Func<Task> act = async () =>
            {
                await foreach (var _ in parser.ParseAsync(new StringReader("Name\na\n"), cts.Token)) { }
            };

            await act.Should().ThrowAsync<OperationCanceledException>();
        }

        public class Record
        {
            public string Name { get; set; }

            public int Value { get; set; }
        }
    }
}
