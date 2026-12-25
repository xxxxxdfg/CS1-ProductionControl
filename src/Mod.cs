using System.Reflection;
using ICities;
using CitiesHarmony.API;
using HarmonyLib;
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("CheckMono")]
namespace ProductionControl {
    public sealed class Mod : IUserMod {
        internal static volatile bool Active;
        public string Name { get { return Language.Pick("Production & Consumption Control","生产与商业消耗调节"); } }
        public string Description { get { return Language.Pick("Adjust industrial output, IT Cluster goods and shop inventory use.","独立调整工业产量、信息技术办公区商品产量和商业库存消耗。"); } }
        public void OnSettingsUI(UIHelperBase helper) { Settings.Menu(helper); }
        public void OnEnabled() {
            Settings.Load();
            Active=true;
            HarmonyHelper.DoOnHarmonyReady(delegate {
                if(!Active)return;
                if(Harmony.HasAnyPatches("local.fastcargogate.industry") || Harmony.HasAnyPatches("local.fastcargogate.commerce")){
                    UnityEngine.Debug.LogWarning("[ProductionControl] Disable the old combined FastCargoGate mod first.");
                    return;
                }
                Commerce.Install();
                Industry.Install();
                Office.Install();
            });
        }
        public void OnDisabled() {
            Active=false;
            if(!HarmonyHelper.IsHarmonyInstalled)return;
            Office.Remove();
            Industry.Remove();
            Commerce.Remove();
        }
    }
}
