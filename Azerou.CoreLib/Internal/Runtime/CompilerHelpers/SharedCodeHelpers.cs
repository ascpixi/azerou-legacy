namespace Internal.Runtime.CompilerHelpers
{
    /// <summary>
    /// These methods are used to implement shared generic code.
    /// </summary>
    internal static class SharedCodeHelpers
    {
        public static unsafe EEType* GetOrdinalInterface(EEType* pType, ushort interfaceIndex)
        {
            //Debug.Assert(interfaceIndex <= pType->NumInterfaces);
            return pType->InterfaceMap[interfaceIndex].InterfaceType;
        }

        public static unsafe EEType* GetCurrentSharedThunkContext()
        {
            // TODO: We should return the current context from the ThunkPool
            // https://github.com/dotnet/runtimelab/issues/1442
            return null;
        }
    }
}
