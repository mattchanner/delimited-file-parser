namespace RPL.DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// An attribute used on a property to mark it as ignored for parsing
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class IgnoreFieldAttribute : Attribute
    {
    }
}
