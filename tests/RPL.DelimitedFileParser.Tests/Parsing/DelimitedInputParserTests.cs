namespace RPL.DelimitedFileParser.Tests.Parsing
{
    using System.IO;

    public abstract class DelimitedInputParserTests<T> where T : class, new()
    {
        public abstract T[] Expected { get; }

        public abstract string Csv { get; }

        public Stream CreateStream()
        {
            return new MemoryStream(System.Text.Encoding.UTF8.GetBytes(this.Csv));
        }
    }
}
