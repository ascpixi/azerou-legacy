namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Specifies that a given function implementation can be overriden by
    /// the compiler.
    /// </summary>
    // Only functions inside the System namespace can be implemented by the compiler.
    // Do not tag any members outside the System.* namespace with this attribute.
    [AttributeUsage(
        AttributeTargets.Method |
        AttributeTargets.Property |
        AttributeTargets.Field |
        AttributeTargets.Constructor
    )]
    internal sealed class IntrinsicAttribute : Attribute { }
}
