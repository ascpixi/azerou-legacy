# Azerou CoreLib Compile Time Constants
When including the Azerou CoreLib, the shared projects can use compile-time constants to cater the runtime library to said project.

These constants include:
- **Binary format:** The executable binary format of the output executable can be specified using the `BINARY_FORMAT` family of constants, e.g. `BINARY_FORMAT_PE` or `BINARY_FORMAT_ELF`. Currently, only `BINARY_FORMAT_PE` is implemented.
- **Architecture:** The architecture that the core library is compiled under can be specified using the `ARCH` family of constants, e.g. `ARCH_AMD64`, `ARCH_IA32`, `ARCH_ARM64`. Currently, only `ARCH_AMD64` is implemented.