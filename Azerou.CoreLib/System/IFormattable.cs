namespace System
{
    // NOTE: Azerou does not support custom IFormatProviders. For this reason,
    //       the "provider" parameters are missing from the method decleration
    //       of the interfaces below.

    /// <summary>
    /// Provides functionality to format the value of an object into a string representation.
    /// </summary>
    public interface IFormattable
    {
        /// <summary>
        /// Formats the value of the current instance using the specified format.
        /// </summary>
        /// <param name="format">The format to use.</param>
        /// <returns>The value of the current instance in the specified format.</returns>
        public string ToString(string? format);
    }

    /// <summary>
    /// Tries to format the value of the current instance into the provided span of characters.
    /// </summary>
    public interface ISpanFormattable
    {
        /// <summary>
        /// Tries to format the value of the current instance into the provided span of characters.
        /// </summary>
        /// <param name="destination">The span in which to write this instance's value formatted as a span of characters.</param>
        /// <param name="charsWritten">When this method returns, contains the number of characters that were written in <paramref name="destination"/>.</param>
        /// <param name="format">A span containing the characters that represent a standard or custom format string that defines the acceptable format for <paramref name="destination"/>.</param>
        /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
        public bool TryFormat(
            Span<char> destination,
            out int charsWritten,
            ReadOnlySpan<char> format
        );
    }
}
