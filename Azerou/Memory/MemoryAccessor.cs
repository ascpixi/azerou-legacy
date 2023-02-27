using System;
using System.Collections.Generic;
using System.Text;

namespace Azerou.Memory
{
    /// <summary>
    /// Provides an abstraction of a region of memory with variable contiguity
    /// to a virtual flat memory model.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MemoryAccessor<T>
    {
        /// <summary>
        /// The amount of elements accessible by the <see cref="MemoryAccessor{T}"/>.
        /// </summary>
        public abstract int Length { get; }

        public T this[int index] {
            get {
                if (index < 0)
                    throw new ArgumentOutOfRangeException(nameof(index), $"The index cannot be negative ({index}).");
                
                return unchecked(this[(uint)index]);
            }

            set {
                if (index < 0)
                    throw new ArgumentOutOfRangeException(nameof(index), $"The index cannot be negative ({index}).");

                unchecked {
                    this[(uint)index] = value;
                }
            }
        }

        public abstract T this[uint index] { get; set; }
    }
}
