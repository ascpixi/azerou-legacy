# Azerou.Memory.ARC
This namespace contains an implementation of Concurrent Deferred Reference Counting (CDRC).
The implementation is based on the paper "Concurrent Deferred Reference Counting with
Constant-Time Overhead, Daniel Anderson, Guy E. Blelloch, Yuanhao Wei.", with suitable
modifications to work as an ARC (Automatic Reference Counting) system.

## Write barriers
By default, NAOT only offers write barriers that are called when a reference
assignment is performed - this is the `RhpAssign*` family of write barriers.
It does not, however, offer any null assignment write barriers - to rectify this issue,
Azerou uses a custom IL weaver to redirect all null assignments to a suitable memory
barrier. In its current implementation, this memory barrier is implemented in
`Azerou.Memory.MemoryManager.AssignNull<T>(ref T)`.

## Avoiding the ARC
Sometimes, in rare scenarios, an unmanaged heap allocation is required - for example,
when handling deallocations, a temporary hash-table needs to be created, which cannot
be counted by the ARC system. For these edge cases, the `Azerou.Memory.Unmanaged` namespace
offers a few unmanaged heap allocation types that can be used to allocate basic structures
or collections on the unmanaged heap. These types should be avoided in most scenarios, as
they need to be freed explictly. All of the instance types in the `Unmanaged` namespace are
structures, meaning they bypass normal object allocation. Unmanaged collection types can be
safely handled using the `using` directive, which will automatically call `Dispose` when said
collections go out of scope. All unmanaged collections have the `ref` constraint, meaning that
they cannot escape to the heap in any scenario; this means that storing them inside non-ref
structs or classes is not possible. This constraint isn't applied to `UnmanagedReference`s, however,
and thus additional precautions should be implemented to ensure an `UnmanagedReference` does not
escape to the heap in any scenario. This means that the following actions are deemed illegal, and
any code performing them should be deemed invalid:
- boxing an `UnmanagedReference`
- assigning an `UnmanagedReference` to any member of a heap-allocated type, such as a class
- using an `UnmanagedReference` as a type parameter of a heap-allocated type, such as a `List<T>`.
