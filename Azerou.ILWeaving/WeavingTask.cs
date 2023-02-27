using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mono.Cecil;

namespace Azerou.ILWeaving
{
    /// <summary>
    /// Represents an IL weaving task, which inserts additional IL
    /// instructions to existing bytecode.
    /// </summary>
    public abstract class WeavingTask
    {
        /// <summary>
        /// Executes the weaving task on the given module.
        /// </summary>
        /// <param name="module">The module reference to modify.</param>
        public abstract void Execute(ModuleDefinition module);
    }
}
