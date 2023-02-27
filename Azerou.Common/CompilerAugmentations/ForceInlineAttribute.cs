using System;
using System.Collections.Generic;

namespace Azerou.Common.CompilerAugmentations
{
    /// <summary>
    /// Specifies that a method should always be inlined.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    internal class ForceInlineAttribute : Attribute
    {
    }
}
