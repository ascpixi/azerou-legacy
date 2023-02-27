# Azerou CoreLib Exception Handling
Exception handling is probably the most complicated task done by the runtime. Azerou features a (nearly) complete port of the default .NET exception handling system, completely written in C#. The following classes are responsible for exception handling:


## Exception handling procedure
When a `throw new Exception()` statement is executed, the following steps are taken:
- The `RhpThrowEx` JIT helper is called - this helper is defined in `exceptions.asm`.
- The `RhThrowEx` C# method is called from the Assembly routine. This method is defined in `RuntimeExceptionHandling` as a RuntimeExport.
- The `ExInfo` structure is filled with information, that then will be used to initialize other objects.
- *Exception dispatch begins.*
- The `StackFrameIterator` instance of the `ExInfo` structure is initialized. `RhpSfiInit` is called, which is defined as a normal C# method without a runtime export in Azerou.
- The `OnFirstChanceException` method is invoked. This method is currently empty, but in the future, this can be used for debugging. This works exactly like the first chance exception system in .NET.
- *Enumeration with the `StackFrameIterator` begins.*
- If no catch handler is found, the `OnUnhandledException` method is called. Otherwise, the second pass begins.
- The `StackFrameIterator` is reset (initialized again), and another enumeration begins.
- Either a `finally` or a `catch` funclet is called. `finally` funclets are called from `InvokeSecondPass`.
- The exception has been handled. The procedure has reached the end.

## Exception handling classes
Many C++ runtime functionality has been ported over to C# for Azerou, and some already existing C# classes related to exception handling have also been adapted to suit Azerou. Sometimes, these classes require heavy modification, and sometimes, they're left untouched.
- `EHEnum` - ported from C++.
- `ExInfo` - implementation moved to its own file and reformatted, but otherwise, functionally equal to .NET's EH version
- `ExKind` - equal to .NET's EH version
- `HwExceptionCode` - equal to .NET's EH version
