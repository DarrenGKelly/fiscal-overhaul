using System;
using System.Reflection;
using FiscalOverhaul.Logic;
using Game.Prefabs;
using Game.Simulation;
using Unity.Collections;
using Unity.Mathematics;

namespace FiscalOverhaul
{
    /// <summary>
    /// The game-side half of the tax engine's guard (<see cref="TaxEngineGuardLogic"/> decides): reads the game version
    /// and checks, by reflection, that vanilla TaxSystem still has the shape <see cref="TaxEngineSystem"/>'s copy relies
    /// on. Checked once, when the engine system is created.
    /// </summary>
    public static class TaxEngineGuard
    {
        /// <summary>The length of TaxSystem.m_TaxRates the copy was taken against.</summary>
        public const int kTaxRateCount = 92;

        /// <summary>The running game's version (Game.Version.current.shortVersion), or "" when it can't be read.</summary>
        public static string GameVersion()
        {
            try
            {
                return Game.Version.current.shortVersion ?? string.Empty;
            }
            catch (Exception e)
            {
                Mod.log.Warn($"TaxEngine: can't read the game version: {e.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Whether vanilla TaxSystem has the private fields and rate array the copy assumes. <paramref name="problem"/>
        /// names the first mismatch.
        /// </summary>
        public static bool StructureOk(TaxSystem taxSystem, out string problem)
        {
            problem = null;
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                Type type = typeof(TaxSystem);
                if (!HasField(type, "m_TaxRates", typeof(NativeArray<int>), flags, ref problem)) return false;
                if (!HasField(type, "m_TaxPaidMultiplier", typeof(float3), flags, ref problem)) return false;
                if (!HasField(type, "m_TaxParameterData", typeof(TaxParameterData), flags, ref problem)) return false;
                if (type.GetMethod("GetTax", BindingFlags.Static | BindingFlags.Public, null, new[] { typeof(Game.Agents.TaxPayer) }, null) == null)
                {
                    problem = "TaxSystem.GetTax(TaxPayer) is missing";
                    return false;
                }
                int length = taxSystem.GetTaxRates().Length;
                if (length != kTaxRateCount)
                {
                    problem = $"TaxSystem.GetTaxRates().Length is {length}, expected {kTaxRateCount}";
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                problem = $"structure check threw: {e.Message}";
                return false;
            }
        }

        /// <summary>
        /// The vanilla demand systems whose private <c>m_TaxSystem</c> field <see cref="DemandTaxViewSystem"/> points at
        /// its view. Each reads only GetTaxRates() and AddReader() through it (game version 1.6.3f1:
        /// ResidentialDemandSystem.cs:487/502, CommercialDemandSystem.cs:610/630, IndustrialDemandSystem.cs:1173/1204).
        /// </summary>
        public static readonly Type[] DemandSystemTypes =
        {
            typeof(ResidentialDemandSystem), typeof(CommercialDemandSystem), typeof(IndustrialDemandSystem),
        };

        /// <summary>
        /// Whether the demand view's swap still fits the game: each <see cref="DemandSystemTypes"/> has a private
        /// <c>m_TaxSystem</c> field of type TaxSystem, and TaxSystem keeps its rates in <c>m_TaxRates</c>
        /// (<c>NativeArray&lt;int&gt;</c>), the field the view sets. <paramref name="problem"/> names the first mismatch.
        /// </summary>
        public static bool DemandStructureOk(out string problem)
        {
            problem = null;
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                if (!HasField(typeof(TaxSystem), "m_TaxRates", typeof(NativeArray<int>), flags, ref problem)) return false;
                // Each type's own field (each declares its own private m_TaxSystem), the resolver the swap uses.
                return DemandSwapLogic.ResolveFields(DemandSystemTypes, "m_TaxSystem", typeof(TaxSystem), out problem) != null;
            }
            catch (Exception e)
            {
                problem = $"demand structure check threw: {e.Message}";
                return false;
            }
        }

        /// <summary>The length of CitizenHappinessSystem.m_HappinessFactors the copy was taken against (27 factors × 16 frames, game version 1.7.0f1; 26 × 16 before).</summary>
        public const int kHappinessFactorCount = 432;

        /// <summary>The length of CitizenHappinessSystem.m_LeisureEffectByQuality (16 leisure qualities × 16 frames, game version 1.7.0f1).</summary>
        public const int kLeisureEffectCount = 256;

        /// <summary>
        /// Whether vanilla CitizenHappinessSystem has the private factor array, leisure-quality array and job handles
        /// <see cref="TaxHappinessSystem"/> writes, and the counts its copy assumes. On success <paramref name="factors"/>
        /// and <paramref name="leisureEffects"/> are vanilla's arrays (the same buffers), <paramref name="lastDeps"/> the
        /// field of its last job handle and <paramref name="leisureReaders"/> the field of the leisure array's readers
        /// (game version 1.7.0f1); <paramref name="problem"/> names the first mismatch.
        /// </summary>
        public static bool HappinessStructureOk(CitizenHappinessSystem system, out NativeArray<int4> factors, out FieldInfo lastDeps, out NativeArray<int3> leisureEffects, out FieldInfo leisureReaders, out string problem)
        {
            factors = default;
            lastDeps = null;
            leisureEffects = default;
            leisureReaders = null;
            problem = null;
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                Type type = typeof(CitizenHappinessSystem);
                FieldInfo factorsField = type.GetField("m_HappinessFactors", flags);
                if (factorsField == null || factorsField.FieldType != typeof(NativeArray<int4>))
                {
                    problem = "CitizenHappinessSystem.m_HappinessFactors is missing or not NativeArray<int4>";
                    return false;
                }
                FieldInfo depsField = type.GetField("m_LastDeps", flags);
                if (depsField == null || depsField.FieldType != typeof(Unity.Jobs.JobHandle))
                {
                    problem = "CitizenHappinessSystem.m_LastDeps is missing or not JobHandle";
                    return false;
                }
                var array = (NativeArray<int4>)factorsField.GetValue(system);
                if (!array.IsCreated || array.Length != kHappinessFactorCount)
                {
                    problem = $"CitizenHappinessSystem.m_HappinessFactors has length {(array.IsCreated ? array.Length : -1)}, expected {kHappinessFactorCount}";
                    return false;
                }
                FieldInfo leisureField = type.GetField("m_LeisureEffectByQuality", flags);
                if (leisureField == null || leisureField.FieldType != typeof(NativeArray<int3>))
                {
                    problem = "CitizenHappinessSystem.m_LeisureEffectByQuality is missing or not NativeArray<int3>";
                    return false;
                }
                FieldInfo readersField = type.GetField("m_LeisureEffectReaders", flags);
                if (readersField == null || readersField.FieldType != typeof(Unity.Jobs.JobHandle))
                {
                    problem = "CitizenHappinessSystem.m_LeisureEffectReaders is missing or not JobHandle";
                    return false;
                }
                var leisure = (NativeArray<int3>)leisureField.GetValue(system);
                if (!leisure.IsCreated || leisure.Length != kLeisureEffectCount)
                {
                    problem = $"CitizenHappinessSystem.m_LeisureEffectByQuality has length {(leisure.IsCreated ? leisure.Length : -1)}, expected {kLeisureEffectCount}";
                    return false;
                }
                factors = array;
                lastDeps = depsField;
                leisureEffects = leisure;
                leisureReaders = readersField;
                return true;
            }
            catch (Exception e)
            {
                problem = $"happiness structure check threw: {e.Message}";
                return false;
            }
        }

        private static bool HasField(Type type, string name, Type expected, BindingFlags flags, ref string problem)
        {
            FieldInfo field = type.GetField(name, flags);
            if (field == null)
            {
                problem = $"TaxSystem.{name} is missing";
                return false;
            }
            if (field.FieldType != expected)
            {
                problem = $"TaxSystem.{name} is {field.FieldType.Name}, expected {expected.Name}";
                return false;
            }
            return true;
        }
    }
}
