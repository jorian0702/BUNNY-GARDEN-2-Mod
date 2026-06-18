using System;
using System.Linq;
using System.Reflection;

var dll = Assembly.LoadFrom(@"d:\SteamLibrary\steamapps\common\BUNNY GARDEN 2\BUNNY GARDEN 2_Data\Managed\Assembly-CSharp.dll");
var gdType = dll.GetType("GB.Game.GameData");
if (gdType == null) { Console.WriteLine("GameData not found!"); return; }

Console.WriteLine("=== GameData METHODS (declared) ===");
foreach (var m in gdType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly).OrderBy(x => x.Name))
{
    var parms = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
    var vis = m.IsPublic ? "pub" : (m.IsFamily ? "prot" : "pri");
    Console.WriteLine($"  {vis} {(m.IsStatic ? "static " : "")}{m.ReturnType.Name} {m.Name}({parms})");
}

Console.WriteLine("\n=== GameData FIELDS (declared) ===");
foreach (var f in gdType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly).OrderBy(x => x.Name))
{
    var vis = f.IsPublic ? "pub" : (f.IsFamily ? "prot" : "pri");
    Console.WriteLine($"  {vis} {(f.IsStatic ? "static " : "")}{f.FieldType.Name} {f.Name}");
}

Console.WriteLine("\n=== Likability/Drunk related methods (all) ===");
foreach (var m in gdType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
    .Where(x => x.Name.IndexOf("Likab", StringComparison.OrdinalIgnoreCase) >= 0
             || x.Name.IndexOf("Drunk", StringComparison.OrdinalIgnoreCase) >= 0
             || x.Name.IndexOf("Sober", StringComparison.OrdinalIgnoreCase) >= 0
             || x.Name.IndexOf("CharData", StringComparison.OrdinalIgnoreCase) >= 0
             || x.Name.IndexOf("PerChar", StringComparison.OrdinalIgnoreCase) >= 0))
{
    var parms = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.FullName} {p.Name}"));
    Console.WriteLine($"  {m.DeclaringType.Name}.{m.Name}({parms}) -> {m.ReturnType.FullName}");
}

var charIdType = dll.GetType("GB.Game.CharID");
if (charIdType != null)
{
    Console.WriteLine("\n=== CharID enum ===");
    foreach (var v in Enum.GetNames(charIdType))
        Console.WriteLine($"  {v} = {(int)Enum.Parse(charIdType, v)}");
}

Console.WriteLine("\n=== GB.Game nested types with 'Char' or 'Per' ===");
foreach (var t in dll.GetTypes().Where(t => t.Namespace == "GB.Game" && (t.Name.Contains("Char") || t.Name.Contains("Per"))))
{
    Console.WriteLine($"\n--- {t.FullName} (base: {t.BaseType?.Name}) ---");
    foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        Console.WriteLine($"  field: {f.FieldType.Name} {f.Name}");
    foreach (var m2 in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly).Take(30))
    {
        var p2 = string.Join(", ", m2.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
        Console.WriteLine($"  method: {m2.ReturnType.Name} {m2.Name}({p2})");
    }
}
