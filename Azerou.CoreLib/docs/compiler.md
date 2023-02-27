# The NativeAOT Compiler
The NativeAOT (NAOT) compiler internally uses RyuJIT to generate machine code. That means that concepts such as JIT helpers or JIT code generation still apply.

## NAOT Intrinsics
Methods, types, and fields can be marked with the `[Intrinsic]` attribute to specify that they can be implemented by the compiler. When the compiler encounters a member it can replace, and it is marked with the `[Intrisic]` attribute, it will emit its own IL. Many of these intrinsics can be found [here](https://github.com/dotnet/runtime/tree/v7.0.2/src/coreclr/tools/Common/TypeSystem/IL/Stubs). 

## JIT helpers
JIT helpers are runtime exports that the JIT can directly call. These helpers are usually prefixed with "Rhp" or "Rh". A list of these helpers can be found [here](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/tools/aot/ILCompiler.Compiler/Compiler/JitHelper.cs#L23). While reading the source code of the .NET runtime, you can notice "Rh*" exports that are not actually JIT helpers, and are actually called by "Rhp*" functions. This is not the case for all "Rh*" methods, though; for example, the `RhDebugBreak`.

Here is a list of the JIT helpers, with some of the more important helpers documented. Please note that these have been sourced by reverse engineering the default .NET Runtime, meaning that this refers to their function in the default .NET Runtime.
- `RhpThrowEx` - called by the JIT whenever an exception is thrown (runtime export)
- `RhpRethrow` - called when an exception is re-thrown (runtime export)
- `ThrowHelpers.ThrowOverflowException` - throw a `OverflowException` (IL call)
- `ThrowHelpers.ThrowIndexOutOfRangeException` - throw a `IndexOutOfRange` (IL call)
- `RhpFallbackFailFast` - called when a fail fast is triggered; in a desktop environment, this would simply terminate the execution of the program, and log the error somewhere. This is called mainly by the runtime. This does not seem to be called by the JIT itself, but is still categorized as a JIT helper. *More documentation is needed - please contribute to this document if you do where this is called from!* (runtime export)
- `ThrowHelpers.ThrowNullReferenceException` - throw a `NullReferenceException` (IL call)
- `ThrowHelpers.ThrowDivideByZeroException` - throw a `DivideByZeroException` (IL call)
- `ThrowHelpers.ThrowArgumentOutOfRangeException` - throw a `ArgumentOutOfRangeException` (IL call)
- `ThrowHelpers.ThrowArgumentException` - throw a `ArgumentException` (IL call)
- `ThrowHelpers.ThrowPlatformNotSupportedException` - throw a `PlatformNotSupportedException` (IL call)
- `ThrowHelpers.ThrowNotImplementedException` - throw a `NotImplementedException` (IL call)
- `ThrowHelpers.ThrowNotImplementedException` - throw a `NotImplementedException` (IL call)
- `RhDebugBreak`
- `RhpAssignRef` - assigns the value of `obj` to the memory location pointed to by `address` (runtime export)
- `RhpCheckedAssignRef` - equivalent to `RhpAssignRef` in Azerou (runtime export)
- `RhpByRefAssignRef` - equivalent to `RhpAssignRef` in Azerou (runtime export)
- `RhpAssignRefEAX`, `RhpAssignRefECX`, `RhpCheckedAssignRefEAX`, `RhpCheckedAssignRefECX` - not required. Defined by [`WriteBarriers.asm`](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime/amd64/WriteBarriers.asm#L158) (runtime exports)
- `RhBox` - boxes the given value type. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/RuntimeExports.cs#L73) for an implementation (runtime export)
- `RhUnbox2` - unboxes the given boxed object. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/RuntimeExports.cs#L204) for an implementation (runtime export)
- `RhUnboxNullable` - unboxes a nullable type. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/RuntimeExports.cs#L218) for an implementation (runtime export)
- `ArrayHelpers.NewObjArray` - Helper for array allocations via `newobj` IL instruction. Dimensions are passed in as block of integers. The content of the dimensions block may be modified by the helper. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/System.Private.CoreLib/src/Internal/Runtime/CompilerHelpers/ArrayHelpers.cs#L17) for an implementation (IL call)
- `RhNewArray` - creates an array of the given type with the specified length. Seems to be optional. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/RuntimeExports.cs#L56) for an implementation (runtime export)
- `RhNewObject` - creates an object of the given type. Seems to be optional. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/RuntimeExports.cs#L21) for an implementation (runtime export)
- `RhpStelemRef` - "Array stelem/ldelema helpers with RyuJIT conventions". Implemented by TypeCast. See this [C# method](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/TypeCast.cs#L742) for a full implementation, or [this minimal implementation](https://github.com/nifanfa/MOOS/blob/v7.0.2/Corlib/Internal/Runtime/CompilerHelpers/StartupCodeHelpers.cs#L112) (runtime export)
- `RhpLdelemaRef` - see [this implementation](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Runtime.Base/src/System/Runtime/TypeCast.cs#L816) (runtime export)
- `memcpy` - copies memory from one region to another (runtime export)
- `memset` - sets a region of memory to the given value (runtime export)
- `LdTokenHelpers.

> **Note**<br>
> RyuJIT uses the `CorInfoHelpFunc` names for JIT helpers internally in its source code.