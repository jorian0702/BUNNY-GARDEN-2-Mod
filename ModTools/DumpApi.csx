// dotnet-script to dump GameData API via reflection
#r "d:\SteamLibrary\steamapps\common\BUNNY GARDEN 2\BUNNY GARDEN 2_Data\Managed\Assembly-CSharp.dll"
#r "d:\SteamLibrary\steamapps\common\BUNNY GARDEN 2\BUNNY GARDEN 2_Data\Managed\UnityEngine.CoreModule.dll"
#r "d:\SteamLibrary\steamapps\common\BUNNY GARDEN 2\BUNNY GARDEN 2_Data\Managed\UnityEngine.dll"

using System;
using System.Reflection;
using System.Linq;

var asm = typeof(GB.Game.GameData).Assembly;
var gdType = typeof(GB.Game.GameData);

Console.WriteLine("=== GameData METHODS ===");
foreach (var m in gdType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
    .OrderBy(x => x.Name))
{
    var parms = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
    Console.WriteLine($"  {(m.IsPublic?"pub":"pri")} {(m.IsStatic?"static ":"")}{m.ReturnType.Name} {m.Name}({parms})");
}

Console.WriteLine("\n=== GameData FIELDS ===");
foreach (var f in gdType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
    .OrderBy(x => x.Name))
{
    Console.WriteLine($"  {(f.IsPublic?"pub":"pri")} {(f.IsStatic?"static ":"")}{f.FieldType.Name} {f.Name}");
}

// Also dump CharID enum
var charIdType = asm.GetType("GB.Game.CharID");
if (charIdType != null)
{
    Console.WriteLine("\n=== CharID enum ===");
    foreach (var v in Enum.GetNames(charIdType))
        Console.WriteLine($"  {v} = {(int)Enum.Parse(charIdType, v)}");
}

// Dump AddLikability method signatures specifically
Console.WriteLine("\n=== AddLikability overloads ===");
foreach (var m in gdType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
    .Where(x => x.Name.Contains("Likability") || x.Name.Contains("likability") || x.Name.Contains("Drunk") || x.Name.Contains("drunk")))
{
    var parms = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.FullName} {p.Name}"));
    Console.WriteLine($"  {m.DeclaringType.Name}.{m.Name}({parms}) -> {m.ReturnType.Name}");
}

// Dump PerCharacterData or similar nested types
Console.WriteLine("\n=== Nested/Related types in GB.Game ===");
foreach (var t in asm.GetTypes().Where(t => t.Namespace == "GB.Game" && (t.Name.Contains("Char") || t.Name.Contains("Per"))))
{
    Console.WriteLine($"\n--- {t.FullName} ---");
    foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly).Take(20))
        Console.WriteLine($"  field: {f.FieldType.Name} {f.Name}");
    foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly).Take(20))
    {
        var parms = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
        Console.WriteLine($"  method: {m.ReturnType.Name} {m.Name}({parms})");
    }
}
