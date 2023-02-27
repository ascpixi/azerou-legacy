using Azerou.ILWeaving.Tasks;
using CommandLine;
using Mono.Cecil;
using System.Diagnostics;

namespace Azerou.ILWeaving
{
    internal class Program
    {
        const int ExitCodeSuccess = 0;      // the weaving process finishes successfully
        const int ExitCodeGenericFail = 1;  // something went wrong in the weaving process
        const int ExitCodeMissingFile = 2;  // a given file path is either invalid or the file does not exist
        const int ExitCodeInvalidPath = 3;  // a given output file path is invalid 

        static IEnumerable<WeavingTask> GetTasks(Options args)
        {
            var tasks = new List<WeavingTask>();

            if(args.NullAssignmentBarrierName != null) {
                var nullBarrierName = args.NullAssignmentBarrierName;

                tasks.Add(new NullAssignMemoryBarrierWeaveTask()
                    {
                        BarrierContainingTypeName = nullBarrierName[..nullBarrierName.LastIndexOf('.')],
                        BarrierMethodName = nullBarrierName[(nullBarrierName.LastIndexOf('.') + 1)..]
                    }
                );
            }

            return tasks;
        }

        sealed class Options
        {
            [Option('i', "input", Required = true, HelpText = "The target .NET assembly to process.")]
            public required string InputPath { get; set; }

            [Option('o', "output", Required = false, HelpText = "The path to write the weaved IL assembly to. If not set, the input file will be overwritten.")]
            public string? OutputPath { get; set; }

            [Option("null-assign-barrier-name", HelpText = "The full method name, including the type, of the null assignment memory barrier.")]
            public string? NullAssignmentBarrierName { get; set; }
        }

        static int Main(string[] args)
        {
            try {
                Parser.Default.ParseArguments<Options>(args).WithParsed(Main);
                return ExitCodeSuccess;
            } catch (Exception ex) {
                Log.Error("an uncaught exception has been thrown!");
                Log.Exception(ex);

                if (Debugger.IsAttached)
                    throw;
                else
                    return ex.HResult;
            }
        }

        static void Main(Options args)
        {
            if(!File.Exists(args.InputPath)) {
                Log.Error($"the file under '{args.InputPath}' doesn't exist!");
                Environment.Exit(ExitCodeMissingFile);
                return;
            }

            if(args.OutputPath != null) {
                if (!IsValidFilePath(args.OutputPath)) {
                    Log.Error($"the output file path '{args.OutputPath}' isn't valid!");
                    Environment.Exit(ExitCodeInvalidPath);
                    return;
                }
            } else {
                args.OutputPath = args.InputPath;
            }
           
            var tasks = GetTasks(args);

            if(!tasks.Any()) {
                Log.Info("no weaving tasks have been defined for the project");

                if (args.OutputPath != args.InputPath) {
                    try {
                        if (File.Exists(args.OutputPath)) {
                            Log.Info($"deleting existing file at '{args.OutputPath}'");
                            File.Delete(args.OutputPath);
                        }

                        File.Copy(args.InputPath, args.OutputPath);
                    }
                    catch (Exception ex) {
                        Log.Error($"couldn't write the weaved IL assembly to '{args.OutputPath}'!");

                        if (Debugger.IsAttached)
                            throw;
                        else
                            TerminateWithException(ex);
                    }
                }

                Environment.Exit(ExitCodeSuccess);
            }

            AssemblyDefinition assembly;
            if(args.InputPath == args.OutputPath) {
                byte[] bytes = File.ReadAllBytes(args.InputPath);
                assembly = AssemblyDefinition.ReadAssembly(new MemoryStream(bytes));
            } else {
                assembly = AssemblyDefinition.ReadAssembly(args.InputPath);
            }

            foreach (var module in assembly.Modules) {
                Log.Info($"weaving module {module.Name} of {assembly.Name}");

                foreach (var task in tasks) {
                    task.Execute(module);
                }
            }

            try {
                if(args.OutputPath != args.InputPath) {
                    if (File.Exists(args.OutputPath)) {
                        Log.Info($"deleting existing file at '{args.OutputPath}'");
                        File.Delete(args.OutputPath);
                    }
                }

                assembly.Write(args.OutputPath);
            }
            catch (Exception ex){
                Log.Error($"couldn't write the weaved IL assembly to '{args.OutputPath}'!");
                
                if (Debugger.IsAttached) throw;
                else TerminateWithException(ex);
            }

            Log.Success("IL weaved successfully!");
        }

        static void TerminateWithException(Exception ex)
        {
            Log.Exception(ex);
            Environment.Exit(ex.HResult);
        }

        static bool IsValidFilePath(string path)
        {
            try {
                _ = new FileInfo(path);
                return true;
            } catch {
                return false;
            }
        }
    }
}