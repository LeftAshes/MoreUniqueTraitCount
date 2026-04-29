using RimWorld;
using System.Reflection;
using Verse;

namespace MoreUniqueTraitCount
{
    [StaticConstructorOnStartup]
    public static class ChangeTraitRange
    {
        static ChangeTraitRange()
        {
            var field = typeof(CompUniqueWeapon).GetField("NumTraitsRange", BindingFlags.Static | BindingFlags.NonPublic);

            field.SetValue(null, new IntRange(1, 5));
        }
    }
}