using Mono.Cecil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azerou.ILWeaving.Tasks
{
    internal class OutOfScopeMemoryBarrierWeaveTask : WeavingTask
    {
        /// <summary>
        /// The name of the method to call when a local variable goes out of scope.
        /// </summary>
        public required string BarrierMethodName { get; set; }

        /// <summary>
        /// The name of the type that contains the barrier method.
        /// </summary>
        public required string BarrierContainingTypeName { get; set; }

        public override void Execute(ModuleDefinition module)
        {

        }
    }
}
