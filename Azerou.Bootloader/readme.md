# Azerou Bootloader
This C# project is an EFI application responsible for setting up a runnable environment for the Azerou kernel. It runs mostly within the EFI boot services, only exiting said mode to pass control over to the kernel.

## Functionality
The Azerou Bootloader is mainly responsible for:
- setting up EFI features such as the watchdog timer,
- querying all system information that can only be fetched during boot services,
- setting up the GOP framebuffer with the highest available resolution,
- loading in the Azerou kernel PE executable and calling the entrypoint method.

## Configuration
The bootloader uses the .NET 7.0 `<PublishAot>` .csproj property, that allows it to be built as a native EFI application. The project references the standard Azerou.CoreLib .NET implementation.
> **Note** <br>
> .NET 7.0 is supported by Visual Studio versions 2022.17.4.3 and up. Older versions may have problems loading the project.

## Compatibility
As the Azerou Bootloader is an EFI application, it only supports supervisors that adhere to the Extended Firmware Interface specification; it does not support the legacy BIOS.