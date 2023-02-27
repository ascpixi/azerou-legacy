# Azerou.ILWeaving
This project is a simple and extensible CIL (Common Intermediate Language) weaving tool that inserts needed IL instructions to existing assemblies.

Currently, only `NullAssignMemoryBarrierWeaveTask` is defined, which inserts memory barrier calls on `null` assignments, as the JIT does not perform these.