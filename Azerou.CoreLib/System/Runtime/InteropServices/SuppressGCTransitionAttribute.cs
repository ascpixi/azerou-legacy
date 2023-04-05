namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Indicates that a garbage collection transition should be skipped when an unmanaged function call is made.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = false)]
    public sealed class SuppressGCTransitionAttribute : Attribute
    {
        public SuppressGCTransitionAttribute()
        {
        }
    }
}
