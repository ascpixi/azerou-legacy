# Azerou Core Runtime Library (CoreLib)
The Azerou CoreLib is a minimal .NET runtime implementation that can be used in C# projects in form factors such as EFI applications and other no-OS forms.

## Getting started
The core library is pretty large; it's easy to get lost amidst all of the classes. Here's a list of folders/namespaces which correspond to different functionalities of the runtime:
- Exception handling
    * `System.Runtime.ExceptionHandling`
    * `System.Runtime.StackFrameIterator`, `System.Runtime.StackFrameIteratorImpl`
    * `System.Runtime.NAOT.*`
- Internal object representation
    * `System.Object`
    * `Internal.Runtime.EEType*`

## Exports required
The following exports are required for the core library to run properly:
- **Single-precision math functions:** _fabs, _fyl2x, _fsqrt, _fcos, _fsin, _fptan, _frndint
- **Double-precision math functions:** _fabsd, _fyl2xd, _fsqrtd, _fcosd, _fsind, _fptand, _frndintd
- **Compiler allocation intrinsics:** work in progress.