using System;
using System.Collections.Generic;

namespace System
{
    /// <summary>
    /// Defines a generalized comparison method that a value type or class implements to create a type-specific comparison method for ordering or sorting its instances.
    /// </summary>
    public interface IComparable<in T>
    {
        /// <summary>
        /// Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object.
        /// </summary>
        /// <param name="other">An object to compare with this instance.</param>
        /// <returns>A value that indicates the relative order of the objects being compared.</returns>
        public int CompareTo(T? other);
    }
}
