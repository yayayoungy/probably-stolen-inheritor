using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

internal static class Program
{
    private static string managedDir = @"C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen\Probably Stolen_Data\Managed";

    private static int Main(string[] args)
    {
        if (args.Length >= 1 && System.IO.Directory.Exists(args[0]))
        {
            managedDir = args[0];
        }
        AssemblyLoadContext.Default.Resolving += (ctx, name) =>
        {
            string candidate = Path.Combine(managedDir, name.Name + ".dll");
            return File.Exists(candidate) ? ctx.LoadFromAssemblyPath(candidate) : null;
        };
        try
        {
            return Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAILED: " + ex);
            return 1;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run()
    {
        // Build two ItemFeature objects, set public + private serialized fields via reflection.
        ItemFeature a = new ItemFeature("DURABILITY_TAG");
        a.identifier = "durability";
        a.featureType = ItemFeature.FeatureType.Normale;
        a.valueStage = ItemFeature.ValueStage.Market;
        a.parentItemUniqueId = 123;
        a.isExposing = true;
        a.isExposable = true;
        a.isPublicHidden = true;
        a.customIntValue1 = 777;
        a.isDisabled = false;
        SetPrivate(a, "publicDisplay", "-10%");
        SetPrivate(a, "actualDisplay", "-20%");
        SetPrivate(a, "removedByTool", "screwdriver");
        SetPrivate(a, "valueModifier", -20);
        SetPrivate(a, "initiallyShown", false);
        SetPrivate(a, "isFeatureExposed", true);
        SetPrivate(a, "isFeatureDiscovered", true);
        SetPrivate(a, "usePreExposeValue", true);
        SetPrivate(a, "preExposeValueModifier", -5);

        ItemFeature b = new ItemFeature(ItemFeature.FeatureType.Event);
        b.identifier = "evt";
        b.parentItemUniqueId = 456;
        b.useCondition = true;

        List<ItemFeature> source = new List<ItemFeature> { a, b };
        Console.WriteLine("Source: " + Describe(a));

        byte[] bytes = ES3.Serialize(source);
        Console.WriteLine("Serialized bytes: " + bytes.Length);
        string b64 = Convert.ToBase64String(bytes);
        List<ItemFeature> copy = ES3.Deserialize<List<ItemFeature>>(Convert.FromBase64String(b64));
        Console.WriteLine("Deserialized count: " + copy.Count);
        ItemFeature c = copy[0];
        Console.WriteLine("Copy:   " + Describe(c));
        bool ok = c.category == a.category && c.identifier == a.identifier && c.featureType == a.featureType
            && c.valueStage == a.valueStage && c.parentItemUniqueId == a.parentItemUniqueId
            && c.isExposing == a.isExposing && c.isExposable == a.isExposable && c.isPublicHidden == a.isPublicHidden
            && c.customIntValue1 == a.customIntValue1
            && Equals(GetPrivate(c, "publicDisplay"), "-10%")
            && Equals(GetPrivate(c, "actualDisplay"), "-20%")
            && Equals(GetPrivate(c, "removedByTool"), "screwdriver")
            && Equals(GetPrivate(c, "valueModifier"), -20)
            && Equals(GetPrivate(c, "initiallyShown"), false)
            && Equals(GetPrivate(c, "isFeatureExposed"), true)
            && Equals(GetPrivate(c, "isFeatureDiscovered"), true)
            && Equals(GetPrivate(c, "usePreExposeValue"), true)
            && Equals(GetPrivate(c, "preExposeValueModifier"), -5)
            && copy[1].featureType == ItemFeature.FeatureType.Event && copy[1].parentItemUniqueId == 456 && copy[1].useCondition;
        Console.WriteLine(ok ? "FEATURE ROUNDTRIP OK" : "FEATURE ROUNDTRIP MISMATCH");
        return ok ? 0 : 1;
    }

    private static void SetPrivate(object obj, string name, object value)
    {
        FieldInfo f = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        f.SetValue(obj, value);
    }

    private static object GetPrivate(object obj, string name)
    {
        FieldInfo f = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        return f.GetValue(obj);
    }

    private static string Describe(ItemFeature f)
    {
        return f.category + "/" + f.identifier + "/" + f.featureType + "/" + f.valueStage + "/" + f.parentItemUniqueId
            + "/pub=" + GetPrivate(f, "publicDisplay") + "/act=" + GetPrivate(f, "actualDisplay")
            + "/tool=" + GetPrivate(f, "removedByTool") + "/mod=" + GetPrivate(f, "valueModifier")
            + "/exp=" + GetPrivate(f, "isFeatureExposed") + "/disc=" + GetPrivate(f, "isFeatureDiscovered");
    }
}
