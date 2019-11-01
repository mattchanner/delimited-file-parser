namespace RPL.DelimitedFileParser.Attributes
{
    using System;

    /// <summary>
    /// A property level attribute used for marking a field as required
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class RequiredFieldAttribute : Attribute
    {
    }
}
