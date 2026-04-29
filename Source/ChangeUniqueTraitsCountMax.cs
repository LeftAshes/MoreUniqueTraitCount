using HarmonyLib;
using RimWorld;
using Verse;

namespace MoreUniqueTraitCount
{
    [HarmonyPatch(typeof(CompUniqueWeapon))]
    public static class ChangeUniqueTraitsCountMax
    {
        static void Postfix()
        {
            AccessTools.Field(typeof(CompUniqueWeapon), "NumTraitsRange").SetValue(null, new IntRange(1, 5));
        }
    }
}