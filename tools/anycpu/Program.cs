// dotnet anycpu.dll <game folder> [.NET runtime folder]
using System;
using System.IO;
using System.Reflection.PortableExecutable;
using Mono.Cecil;

foreach (var path in Directory.GetFiles(args[0], "*.dll", SearchOption.AllDirectories))
{
    try
    {
        using (var fs = File.OpenRead(path))
        using (var pe = new PEReader(fs))
        {
            if (pe.PEHeaders.CorHeader == null) continue;
            if (pe.PEHeaders.CoffHeader.Machine != Machine.Amd64 && (pe.PEHeaders.CorHeader.Flags & CorFlags.Requires32Bit) == 0) continue;
        }
        var resolver = new DefaultAssemblyResolver();
        foreach (var dir in args) resolver.AddSearchDirectory(dir);
        resolver.AddSearchDirectory(Path.Combine(args[0], "smapi-internal"));
        var tmp = path + ".tmp";
        using (var asm = AssemblyDefinition.ReadAssembly(path, new ReaderParameters { AssemblyResolver = resolver }))
        {
            asm.MainModule.Architecture = TargetArchitecture.I386;
            asm.MainModule.Attributes &= ~(ModuleAttributes.Required32Bit | ModuleAttributes.Preferred32Bit);
            asm.Write(tmp);
        }
        File.Move(tmp, path, true);
        Console.WriteLine("patched " + path);
    }
    catch (Exception e) { Console.WriteLine("skip " + path + ": " + e.GetType().Name + " " + e.Message); }
}
