using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace Azerou.ILWeaving.Tasks
{
    /// <summary>
    /// Inserts additional memory barriers for <see langword="null"/>
    /// assignments to compliment existing <c>RhpAssignRef</c> barriers.
    /// </summary>
    internal class NullAssignMemoryBarrierWeaveTask : WeavingTask
    {
        /// <summary>
        /// The name of the method to call when a <see langword="null"/>
        /// assignment is performed.
        /// </summary>
        public required string BarrierMethodName { get; set; }

        /// <summary>
        /// The name of the type that contains the barrier method.
        /// </summary>
        public required string BarrierContainingTypeName { get; set; }

        public override void Execute(ModuleDefinition module)
        {
            // The null assignment memory barrier method signature is as follows:
            //      void RhpAssignNull<T>(ref T)

            var x = module.GetType(BarrierContainingTypeName).Methods[0];

            var barrier =
                module.GetType(BarrierContainingTypeName).Methods
                    .Where(x => x.Name == BarrierMethodName)
                    .Where(x => x.ReturnType.MetadataType == MetadataType.Void)
                    .Where(x => x.GenericParameters.Count == 1)
                    .Where(x => x.Parameters.Count == 1)
                    .Where(x => x.Parameters[0].ParameterType.IsByReference)
                    .Where(x => x.Parameters[0].ParameterType.ContainsGenericParameter)
                    .FirstOrDefault();

            if(barrier == null) {
                Log.Warning($"no null assignment memory barrier method defined as {BarrierContainingTypeName}.{BarrierMethodName}<T>(ref T)");
                return;
            }

            foreach (var type in module.Types) {
                foreach (var method in type.Methods) {
                    if(method == barrier || !method.HasBody) {
                        continue;
                    }

                    for (int i = 0; i < method.Body.Instructions.Count; i++) {
                        var instr = method.Body.Instructions[i];

                        if (instr.OpCode.Code != Code.Ldnull || instr.Next == null) {
                            continue;
                        }

                        // This instruction loads a null to the stack - check if
                        // the instruction proceeding it is either:
                        //      - a "store in static field" instruction (stsfld)
                        //      - a "store in field" instruction (stfld)
                        //      - a "store in argument" instruction (starg/starg.s)
                        //      - a "store in local" instruction (stloc/stloc.*)
                        // ...and if so, generate a ld(x)a instruction. This
                        // instruction will be used as follows:
                        //      ld___a(.s) (operand)
                        //      call (barrier)
                        Instruction ldInstruction;

                        switch (instr.Next.OpCode.Code) {
                            case Code.Stsfld: {
                                var operand = (FieldReference)instr.Next.Operand;

                                if (operand.FieldType.IsValueType)
                                    continue;

                                ldInstruction = Instruction.Create(OpCodes.Ldsflda, operand);
                                break;
                            }
                            case Code.Stfld: {
                                var operand = (FieldReference)instr.Next.Operand;

                                if (operand.FieldType.IsValueType)
                                    continue;

                                ldInstruction = Instruction.Create(OpCodes.Ldflda, operand);
                                break;
                            }
                            case Code.Starg_S:
                            case Code.Starg: {
                                var operand = (ParameterDefinition)instr.Next.Operand;

                                if (operand.ParameterType.IsValueType)
                                    continue;

                                ldInstruction = Instruction.Create(operand.Index <= byte.MaxValue ? OpCodes.Ldarga_S : OpCodes.Ldarga, operand);
                                break;
                            }
                            case Code.Stloc_0:
                            case Code.Stloc_1:
                            case Code.Stloc_2:
                            case Code.Stloc_3:
                            case Code.Stloc_S:
                            case Code.Stloc: {
                                var operand = (VariableDefinition)instr.Next.Operand;

                                if (operand.VariableType.IsValueType)
                                    continue;

                                ldInstruction = operand.Index switch
                                {
                                    0 => Instruction.Create(OpCodes.Stloc_0),  // OperandType = InlineNone, no param
                                    1 => Instruction.Create(OpCodes.Stloc_1),  // same for all other shorthand forms
                                    2 => Instruction.Create(OpCodes.Stloc_2),
                                    3 => Instruction.Create(OpCodes.Stloc_3),
                                    _ => Instruction.Create(operand.Index <= byte.MaxValue ? OpCodes.Ldloca_S : OpCodes.Ldloca, operand),
                                };
                                break;
                            }
                            case Code.Stelem_Any:
                            case Code.Stelem_Ref: {
                                // There should be these instruction(s) before ldnull and stelem:
                                //      - (stack load, e.g. ldloc, ldfld, newarr, dup, etc)
                                //      - ......      ???   
                                //      - ldc.___ (push int to the stack)
                                //      - (ldnull)
                                //      - (stelem)
                                // As these instructions also set up the same environment that a method
                                // call would require, we can simply change ldnull to ldelema, and stelem to call. 

                                var operand = (TypeReference)instr.Next.Operand;

                                if (operand.IsValueType)
                                    continue;

                                // Starting from instr (ldnull), search for the next instruction that has the
                                // stack behavior of "push", ignoring the first hit (as it is the index)
                                TypeReference? arrayStackPush = null;
                                var inspected = instr;
                                bool indexPushEncountered = false;
                                while((inspected = inspected.Previous) != null) {
                                    if(!indexPushEncountered) {
                                        // We're expecting a push of an int
                                        switch (inspected.OpCode.StackBehaviourPush) {
                                            case StackBehaviour.Varpush: // TODO: Investigate this stack behavior further - couldn't find this one out in the wild
                                            case StackBehaviour.Push1:
                                                TypeReference operandTypeValue;

                                                if (inspected.Operand is TypeReference tr)
                                                    operandTypeValue = tr;
                                                else if (inspected.Operand is FieldDefinition fd)
                                                    operandTypeValue = fd.FieldType;
                                                else if (inspected.Operand is VariableDefinition vd)
                                                    operandTypeValue = vd.VariableType;
                                                else if (inspected.Operand is ParameterDefinition pd)
                                                    operandTypeValue = pd.ParameterType;
                                                else continue;

                                                string mt = operandTypeValue.MetadataType.ToString();
                                                if (mt.StartsWith("UInt") || mt.StartsWith("Int"))
                                                    indexPushEncountered = true;

                                                continue;
                                            case StackBehaviour.Pushi:
                                            case StackBehaviour.Pushi8:
                                                indexPushEncountered = true;
                                                continue;
                                        }
                                    }
                                    else {
                                        // We're expecting a push of an array
                                        if (inspected.OpCode.StackBehaviourPush is not StackBehaviour.Push1 or StackBehaviour.Pushref)
                                            continue;

                                        TypeReference operandTypeValue;

                                        if (inspected.Operand is TypeReference tr)
                                            operandTypeValue = tr;
                                        else if (inspected.Operand is FieldDefinition fd)
                                            operandTypeValue = fd.FieldType;
                                        else if (inspected.Operand is VariableDefinition vd)
                                            operandTypeValue = vd.VariableType;
                                        else if (inspected.Operand is ParameterDefinition pd)
                                            operandTypeValue = pd.ParameterType;
                                        else continue;
                                            
                                        if(operandTypeValue.IsArray) {
                                            arrayStackPush = operandTypeValue;
                                            break;
                                        }
                                    }
                                }

                                if(arrayStackPush == null) {
                                    Log.Error($"invalid IL: {instr.Next.OpCode}; expected a push of an integral array index and an array type", method.FullName);
                                    Log.Warning("weaving will continue, but the null memory barrier will not be called");
                                    continue;
                                }

                                ldInstruction = Instruction.Create(OpCodes.Ldelema, arrayStackPush);
                                break;
                            }
                            default:
                                continue;
                        }

                        // Overwrite the two instructions as follows (using a field as an example):
                        //      ldnull            <->   ldflda (operand)
                        //      stfld (operand)   <->   call (barrier)
                        method.Body.Instructions[i] = ldInstruction;
                        method.Body.Instructions[i + 1] = Instruction.Create(OpCodes.Call, barrier);
                    }
                }
            }
        }
    }
}
