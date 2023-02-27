namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Specifies the calling convention required to call methods implemented in unmanaged code.
    /// </summary>
    public enum CallingConvention
    {
        /// <summary>
        /// This member is not actually a calling convention, but instead uses the default platform calling convention. For example, on Windows x86 the default is StdCall and on Linux x86 it is Cdecl.
        /// </summary>
        Winapi = 1,

        /// <summary>
        /// The caller cleans the stack. This enables calling functions with <c>varargs</c>, which makes it appropriate to use for methods that accept a variable number of parameters, such as <c>printf</c>.
        /// </summary>
        Cdecl = 2,

        /// <summary>
        /// The callee cleans the stack.
        /// </summary>
        StdCall = 3,

        /// <summary>
        /// The first parameter is the <see langword="this"/> pointer and is stored in register ECX. Other parameters are pushed on the stack.
        /// </summary>
        ThisCall = 4,

        /// <summary>
        /// Called function pops the arguments from the stack. The first two DWORD or smaller arguments that are found in the argument list from left to right are passed in ECX and EDX registers; all other arguments are passed on the stack from right to left.
        /// </summary>
        // NOTE: Might not be supported. Only documented for purposes other than calling unmanaged code.
        FastCall = 5,
    }
}
