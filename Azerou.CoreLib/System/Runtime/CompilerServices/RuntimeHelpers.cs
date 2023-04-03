namespace System.Runtime.CompilerServices
{
    public class RuntimeHelpers
    {
        public static unsafe int OffsetToStringData => sizeof(IntPtr) + sizeof(int);

        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/Runtime/CompilerServices/RuntimeHelpers.NativeAot.cs#L181
        /// <summary>
        /// Returns a value that indicates whether the specified type is a reference type or a value type that contains references.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <returns><see langword="true"/> if the given type is reference type or value type that contains references; otherwise, <see langword="false"/>.</returns>
        [Intrinsic]
        public static unsafe bool IsReferenceOrContainsReferences<T>()
        {
            var pEEType = EETypePtr.EETypePtrOf<T>();
            return !pEEType.Pointer->IsValueType || pEEType.Pointer->HasGCPointers;
        }
    }
}