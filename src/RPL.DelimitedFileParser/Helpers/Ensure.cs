namespace RPL.DelimitedFileParser
{
    using System;

    /// <summary>
    /// Internal helper used for ensuring predicates are met
    /// </summary>
    internal static class Ensure
    {
        /// <summary>
        /// Verifies that the given instance is not null, and raises a <see cref="ArgumentNullException"/> if it is.
        /// </summary>
        /// <param name="instance">The instance to validate</param>
        /// <param name="name">The name of the instance to use when raising the exception</param>
        public static void IsNotNull(object instance, string name)
        {
            if (instance == null)
                throw new ArgumentNullException(name);
        }

        /// <summary>
        /// Verifies that the given instance is not an empty string, and raises an <see cref="ArgumentException"/> if it is.
        /// </summary>
        /// <param name="instance">The instance to validate</param>
        /// <param name="name">The name of the instance to use when raising the exception</param>
        public static void IsNotEmpty(string instance, string name)
        {
            if (instance.Length == 0)
                throw new ArgumentException($"{name} cannot be empty", name);
        }

        /// <summary>
        /// Verifies that the given string is not null and not empty, raising a <see cref="ArgumentNullException"/> if found to be
        /// null, and an <see cref="ArgumentException"/> when found to be empty
        /// </summary>
        /// <param name="instance">The instance to validate</param>
        /// <param name="name">The name of the instance to use when raising the exception</param>
        public static void IsNotNullOfEmpty(string instance, string name)
        {
            IsNotNull(instance, name);
            IsNotEmpty(instance, name);
        }
    }
}
