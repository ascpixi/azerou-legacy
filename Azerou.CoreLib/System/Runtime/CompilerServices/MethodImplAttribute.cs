namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Specifies the details of how a method is implemented.
    /// </summary>
    [AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
    public sealed class MethodImplAttribute : Attribute
    {
        /// <summary>
        /// Gets the <see cref="MethodImplOptions"/> value describing the attributed method.
        /// </summary>
        public MethodImplOptions Value { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MethodImplAttribute"/> class with the specified <see cref="MethodImplOptions"/> value.
        /// </summary>
        /// <param name="methodImplOptions">A <see cref="MethodImplOptions"/> value specifying properties of the attributed method.</param>
        /// <remarks>
        /// This constructor sets the <c>CorMethodImpl</c> bit fields in the metadata table.
        /// </remarks>
        public MethodImplAttribute(MethodImplOptions methodImplOptions) {
            Value = methodImplOptions;
        }
    }

    /// <summary>
    /// Specifies constants that define the details of how a method is implemented.
    /// </summary>
    [Flags]
    public enum MethodImplOptions
    {
        /// <summary>
        /// The method is implemented in unmanaged code.
        /// </summary>
        Unmanaged = 0x04,

        /// <summary>
        /// The method cannot be inlined. Inlining is an optimization by which a method call is replaced with the method body.
        /// </summary>
        NoInlining = 0x08,

        /// <summary>
        /// The method is declared, but its implementation is provided elsewhere.
        /// </summary>
        ForwardRef = 0x10,

        /// <summary>
        /// The method can be executed by only one thread at a time. Static methods lock on the type, whereas instance methods lock on the instance. Only one thread can execute in any of the instance functions, and only one thread can execute in any of a class's static functions.
        /// </summary>
        Synchronized = 0x20,

        /// <summary>
        /// The method is not optimized by the just-in-time (JIT) compiler or by native code generation when debugging possible code generation problems.
        /// </summary>
        NoOptimization = 0x40,

        /// <summary>
        /// The method signature is exported exactly as declared.
        /// </summary>
        PreserveSig = 0x80,

        /// <summary>
        /// The method should be inlined if possible.
        /// </summary>
        AggressiveInlining = 0x0100,

        /// <summary>
        /// The method contains code that should always be optimized by the just-in-time (JIT) compiler.
        /// <br/><br/>
        /// Use this attribute if running an unoptimized version of the method has undesirable effects, for instance causing too much overhead or extra memory allocation.
        /// <br/><br/>
        /// Methods with this attribute may not have optimal code generation. They bypass the first tier of Tiered Compilation and therefore can't benefit from optimizations that rely on tiering, for example, Dynamic PGO or optimizations based on initialized classes.
        /// </summary>
        AggressiveOptimization = 0x0200,

        /// <summary>
        /// The call is internal, that is, it calls a method that's implemented within the common language runtime.
        /// </summary>
        InternalCall = 0x1000,
    }
}