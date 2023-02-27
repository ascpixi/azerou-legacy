namespace System.Runtime
{
    /// <summary>
    /// Instructs the compiler to export a method under the given symbolic name.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class RuntimeExportAttribute : Attribute
    {
        public RuntimeExportAttribute(string entry) { }
    }
}