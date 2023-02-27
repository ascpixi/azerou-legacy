namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Any method marked with <see cref="UnmanagedCallersOnlyAttribute"/> can be directly called from native code. The function token can be loaded to a local variable using the address-of operator in C# and passed as a callback to a native method.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = false)]
    public sealed class UnmanagedCallersOnlyAttribute : Attribute
    {
        /// <summary>
        /// Optional. If omitted, no named export is emitted during compilation.
        /// </summary>
        public string EntryPoint;

        /// <summary>
        /// Optional. If omitted, the runtime will use the default platform calling convention.
        /// </summary>
        public CallingConvention CallingConvention;

        /// <summary>
        /// Initializes a new <see cref="UnmanagedCallersOnlyAttribute"/> instance.
        /// </summary>
        public UnmanagedCallersOnlyAttribute() { }
    }
}