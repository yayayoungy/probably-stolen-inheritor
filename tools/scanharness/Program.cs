using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

internal static class Program
{
    private static string managedDir = @"C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Probably Stolen_Data\Managed";

    private static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.WriteLine("usage: scanharness <dll> [dll ...] [managedDir]");
            return 2;
        }

        var dlls = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            if (i > 0 && System.IO.Directory.Exists(args[i]))
            {
                managedDir = args[i];
                continue;
            }
            dlls.Add(Path.GetFullPath(args[i]));
        }

        AssemblyLoadContext.Default.Resolving += (ctx, name) =>
        {
            string candidate = Path.Combine(managedDir, name.Name + ".dll");
            return File.Exists(candidate) ? ctx.LoadFromAssemblyPath(candidate) : null;
        };

        try
        {
            return Run(dlls);
        }
        catch (Exception ex)
        {
            Console.WriteLine("HARNESS FAILURE: " + ex);
            return 1;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run(List<string> dlls)
    {
        // The real loader fills ModLoader.gameAssemblyNames with the game's Managed DLLs at startup;
        // mirror that so game assembly references are recognized.
        var namesField = typeof(ModLoader).GetField("gameAssemblyNames", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        var names = (HashSet<string>)namesField.GetValue(null);
        foreach (string dll in System.IO.Directory.GetFiles(managedDir, "*.dll"))
        {
            names.Add(Path.GetFileNameWithoutExtension(dll));
        }

        string folder = Path.GetDirectoryName(dlls[0]);
        ModScanResult result = ModScanner.Scan(dlls, new[] { Path.GetFileNameWithoutExtension(dlls[0]) }, folder, true);
        Console.WriteLine("Error: " + (result.Error ?? "<none>"));
        Console.WriteLine("Refused: " + result.Refused);
        Console.WriteLine("MethodsScanned: " + result.MethodsScanned);
        Console.WriteLine("Capabilities: " + string.Join(", ", result.Capabilities));
        Console.WriteLine("Findings: " + result.Findings.Count + ", HardFlags: " + result.HardFlags.Count + ", Pending: " + result.Pending.Count);
        foreach (ModScanFinding f in result.Findings) Console.WriteLine("  FINDING  " + f);
        foreach (ModScanFinding f in result.HardFlags) Console.WriteLine("  HARDFLAG " + f);
        foreach (ModScanFinding f in result.Pending) Console.WriteLine("  PENDING  " + f);
        return 0;
    }
}

