using Internal.Reflection;
using Internal.Runtime;
using Internal.Runtime.CompilerServices;
using System;
using System.Collections.Concurrent;
using System.Collections.Internal;
using System.Runtime;
using System.Runtime.CompilerServices;

namespace System
{
    // Normally, with reflection, Type has several different implementations. However, as we're running in reflection-free mode,
    // Azerou's Type implementation is based on RuntimeTypeInfo class as defined by System.Private.DisabledReflection. As this is
    // the only implementation we're ever going to use, Azerou's Type is not abstract, and instead is the reflection-free implementation.
    // As a side effect of this unification, Type is now sealed. Most reflection methods can either fail or don't exist at all.
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/System/Type.NativeAot.cs
    // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.DisabledReflection/src/Internal/Reflection/RuntimeTypeInfo.cs

    /// <summary>
    /// Represents type declarations: class types, interface types, array types, value types, enumeration types, type parameters, generic type definitions, and open or closed constructed generic types.
    /// </summary>
    // This is sealed, as there cannot be any more implementations of Type in the Azerou core library.
    public sealed class Type
    {
        private readonly RuntimeTypeHandle typeHandle;
        readonly static RuntimeTypeTable runtimeTypeTable = new();

        /// <summary>
        /// Constructs a new <see cref="Type"/> instance from the given
        /// <see cref="RuntimeTypeHandle"/>. It's recommended to use
        /// <see cref="GetRuntimeTypeInfo(RuntimeTypeHandle)"/> instead,
        /// as this will allocate a new object.
        /// </summary>
        /// <param name="typeHandle">The type handle to assign to the underlying field.</param>
        internal Type(RuntimeTypeHandle typeHandle)
        {
            this.typeHandle = typeHandle;
        }

        /// <summary>
        /// Gets the pointer of the <see cref="EEType"/> of the underlying type handle
        /// in the form of a managed method table pointer.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] 
        internal EETypePtr GetEETypePtr() => typeHandle.ObjEETypePointer;

        /// <summary>
        /// Gets the pointer of the <see cref="EEType"/> of the underlying type handle.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal unsafe EEType* GetEEType() => typeHandle.ObjEETypePointer.Pointer;

        /// <summary>
        /// Gets the runtime type from the given <see cref="RuntimeTypeHandle"/> instance.
        /// </summary>
        // RuntimeTypeInfo = Type, as it's merged in Azerou.
        internal static Type GetRuntimeTypeInfo(RuntimeTypeHandle typeHandle)
        {
            return RuntimeTypeTable.Table.GetOrAdd(new RuntimeTypeHandleKey(typeHandle));
        }

        #region Default CLR Type implementation
        // This region defines some of the default CLR methods/properties of Type.

        /// <summary>
        /// Represents an empty array of type <see cref="Type"/>.
        /// </summary>
        public static readonly Type[] EmptyTypes = Array.Empty<Type>();

        #region Group: Property Implementations
        /// <summary>
        /// Gets the type from which the current <see cref="Type"/> directly inherits.
        /// </summary>
        public unsafe Type? BaseType {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get {
                var bType = GetEEType()->BaseType;
                if(bType == null) {
                    return null;
                }

                return new Type(new RuntimeTypeHandle(bType));
            }
        }

        private static string? GetNameByElementType(EETypeElementType type)
        {
            return type switch
            {
                EETypeElementType.Void => "Void",
                EETypeElementType.Boolean => "Boolean",
                EETypeElementType.Char => "Char",
                EETypeElementType.SByte => "SByte",
                EETypeElementType.Byte => "Byte",
                EETypeElementType.Int16 => "Int16",
                EETypeElementType.UInt16 => "UInt16",
                EETypeElementType.Int32 => "Int32",
                EETypeElementType.UInt32 => "UInt32",
                EETypeElementType.Int64 => "Int64",
                EETypeElementType.UInt64 => "UInt64",
                EETypeElementType.IntPtr => "IntPtr",
                EETypeElementType.UIntPtr => "UIntPtr",
                EETypeElementType.Single => "Single",
                EETypeElementType.Double => "Double",
                EETypeElementType.SzArray or EETypeElementType.Array or EETypeElementType.SystemArray => "Array",
                _ => null,
            };
        }

        /// <summary>
        /// Gets the fully qualified name of the type, including its namespace but not its assembly.
        /// This method will return <see langword="null"/> if used on any non-primitive or non-well-known type.
        /// </summary>
        public unsafe string? FullName {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get {
                var name = GetNameByElementType(GetEEType()->ElementType);
                return name != null ? "System." + name : null;
            }
        }

        /// <summary>
        /// Gets an array of the generic type arguments for this type.
        /// </summary>
        public unsafe Type[] GenericTypeArguments {
            get {
                var eeType = GetEEType();
                var argTypes = new Type[eeType->GenericArgumentCount];

                for (int i = 0; i < eeType->GenericArgumentCount; i++) {
                    argTypes[i] = new Type(new RuntimeTypeHandle(eeType->GenericArguments[i].Value));
                }

                return argTypes;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Type"/> is abstract and must be overridden.
        /// </summary>
        public unsafe bool IsAbstract => GetEEType()->IsAbstract;

        /// <summary>
        /// Gets a value that indicates whether the type is an array.
        /// </summary>
        public unsafe bool IsArray => GetEEType()->IsArray;

        /// <summary>
        /// Gets a value indicating whether the Type is passed by reference.
        /// </summary>
        public unsafe bool IsByRef => GetEEType()->IsByRefType;

        /// <summary>
        /// Gets a value that indicates whether the type is a byref-like structure.
        /// </summary>
        public unsafe bool IsByRefLike => GetEEType()->IsByRefLike;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Type"/> is a class or a delegate; that is, not a value type or interface.
        /// </summary>
        public unsafe bool IsClass => !GetEEType()->IsInterface && !GetEEType()->IsValueType;

        /// <summary>
        /// Gets a value indicating whether the current type is a generic type.
        /// </summary>
        public unsafe bool IsGenericType => GetEEType()->IsGeneric;

        /// <summary>
        /// Gets a value indicating whether the current <see cref="Type"/> represents a generic type definition, from which other generic types can be constructed.
        /// </summary>
        public unsafe bool IsGenericTypeDefinition => GetEEType()->IsGenericTypeDefinition;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Type"/> is an interface; that is, not a class or a value type.
        /// </summary>
        public unsafe bool IsInterface => GetEEType()->IsInterface;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Type"/> is a pointer.
        /// </summary>
        public unsafe bool IsPointer => GetEEType()->IsPointerType;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Type"/> is one of the primitive types.
        /// </summary>
        public unsafe bool IsPrimitive => GetEEType()->IsPrimitive;

        /// <summary>
        /// Gets a value that indicates whether the type is an array type that can represent only a single-dimensional array with a zero lower bound.
        /// </summary>
        public unsafe bool IsSzArray => GetEEType()->IsSzArray;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Type"/> is a value type.
        /// </summary>
        public unsafe bool IsValueType => GetEEType()->IsValueType;

        /// <summary>
        /// Gets the handle for the current <see cref="Type"/>.
        /// </summary>
        public RuntimeTypeHandle TypeHandle => typeHandle;

        /// <summary>
        /// The name of the type. This method will return <see langword="null"/> if used on any
        /// non-primitive or non-well-known type.
        /// </summary>
        // Getting the name for custom types is not defined within NativeAOT in no-reflection mode.
        // This will only return a name if the type is well-known. Everything else will return a null.
        public unsafe string? Name => GetNameByElementType(GetEEType()->ElementType);
        #endregion

        #region Group: Method Implementations
        /// <summary>
        /// Determines if the underlying system type of the current Type is the same as the underlying system type of the specified Type.
        /// </summary>
        /// <param name="o">The object whose underlying system type is to be compared with the underlying system type of the current <see cref="Type"/>.</param>
        /// <returns><see langword="true"/> if the underlying system type of <paramref name="o"/> is the same as the underlying system type of the current <see cref="Type"/>; otherwise, <see langword="false"/>.</returns>
        public bool Equals(Type? o) => o != null && o == this;

        /// <summary>
        /// Gets all the interfaces implemented or inherited by the current <see cref="Type"/>.
        /// </summary>
        /// <returns>An array of Type objects representing all the interfaces implemented or inherited by the current <see cref="Type"/> <b>or</b> an empty array of type <see cref="Type"/>, if no interfaces are implemented or inherited by the current <see cref="Type"/>.</returns>
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.DisabledReflection/src/Internal/Reflection/RuntimeTypeInfo.cs#L125
        public unsafe Type[] GetInterfaces()
        {
            int count = GetEEType()->NumInterfaces;
            if (count == 0)
                return Type.EmptyTypes;

            var result = new Type[count];
            for (int i = 0; i < result.Length; i++) {
                result[i] = new Type(new RuntimeTypeHandle(GetEEType()->InterfaceMap[i].InterfaceType));
            }

            return result;
        }

        static unsafe RuntimeTypeHandle GetRelatedParameterTypeHandle(RuntimeTypeHandle parameterTypeHandle)
        {
            var elementType = parameterTypeHandle.GetEEType()->RelatedParameterType;
            return new RuntimeTypeHandle(elementType);
        }

        /// <summary>
        /// Returns the <see cref="Type"/> of the object encompassed or referred to by the current array, pointer or reference type.
        /// </summary>
        /// <returns>The <see cref="Type"/> of the object encompassed or referred to by the current array, pointer, or reference type, or <see langword="null"/> if the current <see cref="Type"/> is not an array or a pointer, or is not passed by reference, or represents a generic type or a type parameter in the definition of a generic type or generic method.</returns>
        public unsafe Type? GetElementType()
        {
            if (typeHandle.GetEEType()->IsArray || typeHandle.GetEEType()->IsPointerType || typeHandle.GetEEType()->IsByRefType) {
                return GetRuntimeTypeInfo(GetRelatedParameterTypeHandle(typeHandle));
            }

            return null;
        }

        /// <summary>
        /// Determines whether an instance of a specified type <paramref name="c"/> can be assigned to a variable of the current type.
        /// </summary>
        /// <param name="c">The type to compare with the current type.</param>
        public unsafe bool IsAssignableFrom(Type c)
        {
            if (c == null)
                return false;

            if (object.ReferenceEquals(c, this))
                return true;

            //c = c.UnderlyingSystemType;

            Type typeInfo = c;
            var toTypeInfo = this;

            //if (typeInfo is not RuntimeType)
            //    return false;  // Desktop compat: If typeInfo is null, or implemented by a different Reflection implementation, return "false."

            var fromTypeInfo = typeInfo;

            var toTypeHandle = toTypeInfo.typeHandle;
            var fromTypeHandle = fromTypeInfo.typeHandle;

            if (toTypeHandle.HandleValue.Pointer->IsGenericTypeDefinition || fromTypeHandle.HandleValue.Pointer->IsGenericTypeDefinition)
                return false; // not supported

            if (TypeCast.AreTypesAssignable(toTypeHandle.GetEEType(), fromTypeHandle.GetEEType()))
                return true;

            return false;
        }

        //public Type MakeArrayType()
        //{
        //    // We support enough of MakeArrayType to make enum operations work
        //    if (IsPrimitive) {
        //        if (this == typeof(sbyte))
        //            return typeof(sbyte[]);
        //        else if (this == typeof(byte))
        //            return typeof(byte[]);
        //        else if (this == typeof(short))
        //            return typeof(short[]);
        //        else if (this == typeof(ushort))
        //            return typeof(ushort[]);
        //        else if (this == typeof(int))
        //            return typeof(int[]);
        //        else if (this == typeof(uint))
        //            return typeof(uint[]);
        //        else if (this == typeof(long))
        //            return typeof(long[]);
        //        else if (this == typeof(ulong))
        //            return typeof(ulong[]);
        //    }

        //    return base.MakeArrayType();
        //}
        #endregion
        #endregion

        /// <summary>
        /// Gets the type referenced by the specified type handle.
        /// </summary>
        /// <param name="handle">The object that refers to the type.</param>
        /// <returns>The type referenced by the specified <see cref="RuntimeTypeHandle"/>, or <see langword="null"/> if the Value property of <paramref name="handle"/> is <see langword="null"/>.</returns>
        public static Type? GetTypeFromHandle(RuntimeTypeHandle handle)
        {
            return handle.Value != IntPtr.Zero ? new Type(handle) : null;
        }

        // NAOT intrinsic defined in:
        // https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/tools/aot/ILCompiler.Compiler/IL/ILImporter.Scanner.cs#L1283
        [Intrinsic]
        public static bool operator ==(Type? left, Type? right)
        {
            if(left is null) {
                return right is null;
            }

            if(right is null) {
                return false; // we already checked if the left-hand side is null
            }

            return RuntimeTypeHandle.GetValueInternal(left.typeHandle) == RuntimeTypeHandle.GetValueInternal(right.typeHandle);
        }

        [Intrinsic]
        public static bool operator !=(Type? left, Type? right) => !(left == right);

        public override bool Equals(object? o) => o != null && o is Type type && this == type;

        public override int GetHashCode() => typeHandle.GetHashCode();

        /// <summary>
        /// Represents a key for a <see cref="RuntimeTypeHandle"/>.
        /// </summary>
        struct RuntimeTypeHandleKey : IEquatable<RuntimeTypeHandleKey>
        {
            public RuntimeTypeHandleKey(RuntimeTypeHandle typeHandle)
            {
                TypeHandle = typeHandle;
            }

            public RuntimeTypeHandle TypeHandle { get; }

            public override bool Equals(object? obj)
            {
                if (!(obj is RuntimeTypeHandleKey other))
                    return false;

                return Equals(other);
            }

            public bool Equals(RuntimeTypeHandleKey other) => TypeHandle.Equals(other.TypeHandle);

            public override int GetHashCode() => TypeHandle.GetHashCode();
        }

        sealed class RuntimeTypeTable : ConcurrentUnifierW<RuntimeTypeHandleKey, RuntimeTypeInfo>
        {
            protected sealed override Type Factory(RuntimeTypeHandleKey key)
            {
                return new Type(key.TypeHandle);
            }

            public static readonly RuntimeTypeTable Table = new();
        }
    }
}
