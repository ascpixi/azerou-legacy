namespace System.Runtime.NAOT.SEH
{
    internal enum SEHExceptionDisposition
    {
        ExceptionContinueExecution,
        ExceptionContinueSearch,
        ExceptionNestedException,
        ExceptionCollidedUnwind,
    }
}
