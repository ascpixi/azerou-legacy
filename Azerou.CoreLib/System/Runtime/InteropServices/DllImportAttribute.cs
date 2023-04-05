namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Indicates that the attributed method is exposed by an unmanaged library as a static entry point.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = false)]
    public sealed class DllImportAttribute : Attribute
    {
        /// <summary>
        /// Indicates the name or ordinal of the library entry point to be called.
        /// </summary>
        public string? EntryPoint;

        /// <summary>
        /// Indicates how to marshal string parameters to the method and controls name mangling.
        /// </summary>
        public CharSet CharSet;

        /// <summary>
        /// Indicates whether the callee sets an error (SetLastError on Windows or errno on other platforms) before returning from the attributed method.
        /// </summary>
        [Obsolete("This field does not have an effect in Azerou.")]
        public bool SetLastError;

        /// <summary>
        /// Controls whether the CharSet field causes the common language runtime to search an
        /// unmanaged library for entry-point names other than the one specified.
        /// </summary>
        public bool ExactSpelling;

        /// <summary>
        /// Indicates the calling convention of an entry point.
        /// </summary>
        public CallingConvention CallingConvention;

        /// <summary>
        /// Enables or disables best-fit mapping behavior when converting Unicode characters to ANSI characters.
        /// </summary>
        public bool BestFitMapping;

        /// <summary>
        /// Indicates whether unmanaged methods that have HRESULT return values are directly translated or whether HRESULT return values are automatically converted to exceptions.
        /// </summary>
        public bool PreserveSig;

        /// <summary>
        /// Enables or disables the throwing of an exception on an unmappable Unicode character that is converted to an ANSI "?" character.
        /// </summary>
        public bool ThrowOnUnmappableChar;

        /// <summary>
        /// Gets the name of the library that contains the entry point.
        /// Set to <c>*</c> to import a symbol that is expected to be
        /// linked from a static library.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DllImportAttribute"/> class with the
        /// name of the library containing the method to import.
        /// </summary>
        /// <param name="dllName">The name of the library that contains the unmanaged method. Set to <c>*</c> to import a symbol that is expected to be linked from a static library.</param>
        public DllImportAttribute(string dllName)
        {
            Value = dllName;
        }
    }
}
