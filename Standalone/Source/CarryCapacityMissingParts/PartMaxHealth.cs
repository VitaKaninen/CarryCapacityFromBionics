using System;
using System.Reflection;
using Verse;

namespace Vita.CarryCapacityFromBionics.MissingParts
{
    internal static class PartMaxHealth
    {
        private static readonly Func<BodyPartRecord, Pawn, bool, float> ebfMaxHealth = FindEbf();

        internal static float Get(BodyPartRecord part, Pawn pawn)
        {
            return ebfMaxHealth != null ? ebfMaxHealth(part, pawn, true) : part.def.GetMaxHealth(pawn);
        }

        private static Func<BodyPartRecord, Pawn, bool, float> FindEbf()
        {
            MethodInfo method = GenTypes.GetTypeInAnyAssembly("EBF.EBFEndpoints")?.GetMethod(
                "GetMaxHealthWithEBF",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(BodyPartRecord), typeof(Pawn), typeof(bool) },
                null);
            return method == null
                ? null
                : (Func<BodyPartRecord, Pawn, bool, float>)Delegate.CreateDelegate(typeof(Func<BodyPartRecord, Pawn, bool, float>), method, false);
        }
    }
}
