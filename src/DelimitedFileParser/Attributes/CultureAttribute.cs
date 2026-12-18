namespace DelimitedFileParser.Attributes
{
    using System;
    using System.Globalization;

    /// <summary>
    /// A class level attribute used for specifying the culture used to parse numbers and dates.
    /// When absent, <see cref="CultureInfo.CurrentCulture"/> is used at the time of parsing.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CultureAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CultureAttribute"/> class
        /// </summary>
        /// <param name="name">The culture name, e.g. "en-GB". An empty string means the invariant culture.</param>
        public CultureAttribute(string name)
        {
            this.Culture = CultureInfo.GetCultureInfo(name);
        }

        /// <summary>
        /// Gets the culture to use when parsing
        /// </summary>
        public CultureInfo Culture { get; }
    }
}
