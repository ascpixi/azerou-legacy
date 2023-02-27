# Classlib functions
The .NET Runtime frequently refers to "classlib" functions within its source code. These functions are normally defined [here](https://github.com/dotnet/runtime/blob/v7.0.2/src/coreclr/nativeaot/Bootstrap/main.cpp#L119). The reason for this system is because of (past) NAOT configurations, where CoreLib was seperate from the runtime (and in general not a singular entity, i.e. there could be multiple CoreLibs using the same runtime). This is not the case with Azerou, as every executable gets its own copy of the runtime, which in turn is stripped for each executable that includes it so that no unused core library code is included.

Code that gets a "classlib function" or a "classlib exception" can be safely replaced with a direct call instead.

This also relates to the `INPLACE_RUNTIME` constant, where it defines that CoreLib is merged into the runtime. When porting code from the original .NET Runtime, this constant should be assumed to be set to `true`.

<!-- Thanks to SingleAccretion for giving me a lot of insight on this topic! - asc -->