namespace RPL.DelimitedFileParser.Tests.Utilities
{
    using System;
    using System.Globalization;
    using System.Threading;

    internal class LocaleSwitcher : IDisposable
    {
        private readonly CultureInfo currentCulture;

        private readonly CultureInfo currentUICulture;

        public LocaleSwitcher(CultureInfo culture)
        {
            this.currentCulture = Thread.CurrentThread.CurrentCulture;
            this.currentUICulture = Thread.CurrentThread.CurrentUICulture;

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        public void Dispose()
        {
            Thread.CurrentThread.CurrentCulture = this.currentCulture;
            Thread.CurrentThread.CurrentUICulture = this.currentUICulture;
        }
    }
}
