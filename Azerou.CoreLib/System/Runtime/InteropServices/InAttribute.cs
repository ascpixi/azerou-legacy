// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Indicates that data should be marshaled from the caller to the callee, but not back to the caller.
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
    public sealed class InAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InAttribute"/> class.
        /// </summary>
        public InAttribute()
        {
        }
    }
}