using System;
using System.Collections.Generic;
using System.Linq;
using OpenMcdf;
using System.IO;
using System.Text;


namespace ReadVBA
{
    class Program
    {
        private static string filename = "";
        private static string vba_file = "";
        private static string module = "";
        private static string outFilename = "";
        private static bool list_modules = false;

        public static void PrintHelp()
        {
            Utils.HelpMenu();
        }
        static void Main(string[] args)
        {
            try
            {
                if (args.Length == 0 || args.Contains("-h"))
                {
                    PrintHelp();
                    return;
                }

                Dictionary<string, string> argDict = Utils.ParseArgs(args);

                if (argDict.ContainsKey("f"))
                {
                    filename = argDict["f"];
                }
                else
                {
                    Console.WriteLine("\n[!] Missing file (-f)\n");
                    return;
                }

                try
                {
                    CompoundFile cf = new CompoundFile(filename, CFSUpdateMode.Update, 0);
                    CFStorage commonStorage = cf.RootStorage;

                    // Grab data from "dir" module stream. Used to retrieve list of module streams in document.
                    byte[] dirStream = Utils.Decompress(commonStorage.GetStorage("VBA").GetStream("dir").GetData());
                    List<Utils.ModuleInformation> vbaModules = Utils.ParseModulesFromDirStream(dirStream);

                    byte[] streamBytes;
                    foreach (var vbaModule in vbaModules)
                    {
                        Console.WriteLine("\n[*] VBA module name: " + vbaModule.moduleName);
                        //Console.WriteLine("\n[*] Offset for code: " + vbaModule.textOffset);

                        // Get the CompressedSourceCode from module   
                        streamBytes = commonStorage.GetStorage("VBA").GetStream(vbaModule.moduleName).GetData();
                        Console.WriteLine(Utils.GetVBATextFromModuleStream(streamBytes, vbaModule.textOffset));
                    }

                    cf.Close();
                }

                // Error handle for file not found
                catch (FileNotFoundException ex) when (ex.Message.Contains("Could not find file"))
                {
                    Console.WriteLine("\n[!] Could not find path or file (-f). \n");
                }

                // Error handle when document is not OLE/CFBF format
                catch (CFFileFormatException)
                {
                    Console.WriteLine("\n[!] Incorrect filetype (-f). Must be an OLE strucutred file. ReadVBA supports .doc, .xls, or .pub documents.\n");
                }
            }
            // Error handle for incorrect use of flags
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("\n[!] Flag (-f) needs an argument. Make sure you have provided these flags an argument.\n");
            }
        }
    }
}
