using Internal.Runtime;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/Object.NativeAot.cs
// https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Object.cs

namespace System
{
    // The memory layout of a CLR heap-allocated object is as follows:
    //      ┌─ Bytes ──┬── Description ───────────────────────────┐
    //  -8  │  4       │   Padding                                │
    //  -4  │  4       │   Sync block (syncblk); used for locks   │
    //   0  │  8       │   Method table (EEType) pointer          │ < object reference
    //   8  │  n       │   Object data, dependent on the type     │
    //      └─────────────────────────────────────────────────────┘
    // Please note that Azerou also allocates a small header before this data,
    // that contains information required for CDRC. The amount of bytes allocated
    // for each object is determined using a runtime import.

    /// <summary>
    /// Supports all classes in the .NET class hierarchy and provides low-level services to derived classes. This is the ultimate base class of all .NET classes; it is the root of the type hierarchy.
    /// </summary>
    public unsafe class Object
    {
        // The layout of object is a contract with the compiler.
        /// <summary>
        /// The method table of the object.
        /// </summary>
        internal EEType* ObjEEType;

        /// <summary>
        /// A managed pointer to the method table.
        /// </summary>
        internal EETypePtr ObjEETypePointer => new(ObjEEType);

        /// <summary>
        /// Initializes a new instance of the <see cref="Object"/> class.
        /// </summary>
        public Object() { }

        /// <summary>
        /// Allows an object to try to free resources and perform other cleanup operations before it is reclaimed by garbage collection.
        /// </summary>
        // CONTRACT with runtime: This method's virtual slot number is hardcoded in the binder. It is an
        // implementation detail where it winds up at runtime.
        // **** Do not add any virtual methods in this class ahead of this ****
        ~Object() { }

        /// <summary>
        /// Determines whether the specified object is equal to the current object.
        /// </summary>
        /// <param name="o">The object to compare with the current object.</param>
        /// <returns><see langword="true"/> if the specified object is equal to the current object; otherwise, <see langword="false"/>.</returns>
        // https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Object.cs#L48
        public virtual bool Equals(object? o) => this == o;

        // NOTE: The default .NET implementation uses random values. The Azerou implementation uses the object's memory address as the hash-code.
        /// <summary>
        /// Serves as the default hash function.
        /// </summary>
        /// <returns>A hash code for the current object.</returns>
        public virtual unsafe int GetHashCode()
        {
            ulong thisPtr = (ulong)GetObjectPointer();

            // Dividing allows us to generate unique hash codes for bigger address spaces, at the risk of hash collisions.
            return unchecked((int)(thisPtr / (ulong)sizeof(EEType)));
        }

        /// <summary>
        /// Gets the pointer to this object.
        /// </summary>
        /// <returns>The pointer to this object, including its raw type header information.</returns>
        protected unsafe void* GetObjectPointer()
        {
            // We use the method table (EEType) of the object as an anchor.
            fixed(EEType** self = &ObjEEType) {
                return self;
            }
        }

        // TODO: Better stringification
        /// <summary>
        /// Returns a string that represents the current object.
        /// </summary>
        /// <returns>A string that represents the current object.</returns>
        public virtual string ToString() => "System.Object";

        /// <summary>
        /// Gets the <see cref="Type"/> of the current instance.
        /// </summary>
        /// <returns>The exact runtime type of the current instance.</returns>
        public Type GetType()
        {
            var type = Type.GetTypeFromHandle(new RuntimeTypeHandle(ObjEETypePointer));

            if(type == null) {
                // this should never occur!
                Debug.LogError("Type.GetTypeFromHandle using an EETypePtr of an object returned null. This might mean that the object's header is corrupted.");
                throw new NullReferenceException("The internal method table that represents the type information of the object is null.");
            }

            return type;
        }

        /// <summary>
        /// Determines whether the specified <see cref="Object"/> instances are the same instance.
        /// </summary>
        /// <param name="objA">The first object to compare.</param>
        /// <param name="objB">The second object to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="objA"/> is the same instance as <paramref name="objB"/> or if both are <see langword="null"/>; otherwise, <see langword="false"/>.</returns>
        public static bool ReferenceEquals(object? objA, object? objB)
        {
            if (objA == null)
                return objB == null;

            if (objB == null)
                return false;

            return objA.GetObjectPointer() == objB.GetObjectPointer();
        }

#if !GC_IMPLEMENTED
        public virtual void Dispose()
        {
            Platform.Free(GetObjectPointer());
        }
#endif

        [StructLayout(LayoutKind.Sequential)]
        private class RawData
        {
            public byte Data;
        }

        /// <summary>
        /// Return beginning of all data (excluding ObjHeader and MethodTable*) within this object.
        /// Note that for strings/arrays this would include the Length as well.
        /// </summary>
        public ref byte GetRawData()
        {
            return ref Unsafe.As<RawData>(this).Data;
        }

        /// <summary>
        /// Return size of all data (excluding ObjHeader and MethodTable*).
        /// Note that for strings/arrays this would include the Length as well.
        /// </summary>
        public uint GetRawDataSize()
        {
            return ObjEETypePointer.BaseSize - (uint)sizeof(ObjHeader) - (uint)sizeof(EEType*);
        }

        /// <summary>
        /// Called before the garbage collector decides to delete the object from memory.
        /// </summary>
        internal virtual void GCFinalize() { }
    }
}
