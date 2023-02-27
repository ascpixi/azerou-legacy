# Azerou.Memory.ARC.SMR
This namespace contains Safe Memory Reclamation (SMR) backends for the
MemoryManager class. Each implementation offers different improvements
and caveats. Currently, only the default hazard pointer backend is
implemented. The backend to use is determined with the `Azerou.csproj`
build file.