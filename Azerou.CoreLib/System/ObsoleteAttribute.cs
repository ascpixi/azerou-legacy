using System;
using System.Collections.Generic;
using System.Text;

namespace System
{
    /// <summary>
    /// Marks the program elements that are no longer in use, or should not be used.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Delegate, Inherited = false)]
    public sealed class ObsoleteAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObsoleteAttribute"/> class with default properties.
        /// </summary>
        public ObsoleteAttribute()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObsoleteAttribute"/> class with a specified workaround message.
        /// </summary>
        /// <param name="message">The text string that describes alternative workarounds.</param>
        public ObsoleteAttribute(string? message)
        {
            Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObsoleteAttribute"/> class with a workaround message and a Boolean value indicating whether the obsolete element usage is considered an error.
        /// </summary>
        /// <param name="message">The text string that describes alternative workarounds.</param>
        /// <param name="error"><see langword="true"/> if the obsolete element usage generates a compiler error; <see langword="false"/> if it generates a compiler warning.</param>
        public ObsoleteAttribute(string? message, bool error)
        {
            Message = message;
            IsError = error;
        }

        /// <summary>
        /// Gets the workaround message.
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Gets a value that indicates whether the compiler will treat usage of the obsolete program element as an error.
        /// </summary>
        public bool IsError { get; }

        /// <summary>
        /// Gets or sets the ID that the compiler will use when reporting a use of the API.
        /// </summary>
        public string? DiagnosticId { get; set; }

        /// <summary>
        /// Gets or sets the URL for corresponding documentation. The API accepts a format string instead of an actual URL, creating a generic URL that includes the diagnostic ID.
        /// </summary>
        public string? UrlFormat { get; set; }
    }
}
