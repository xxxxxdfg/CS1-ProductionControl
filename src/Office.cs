using System;
using System.Reflection;
using HarmonyLib;
namespace ProductionControl {
    // A separate owner lets the other controls keep working if this method changes.
    internal static class Office {
        const string Id="io.github.xxxxxdfg.productioncontrol.office";
        static Harmony patch;
        internal static void Apply() {
            if(patch!=null)return;
            var target=AccessTools.DeclaredMethod(typeof(OfficeBuildingAI),"SimulationStepActive");
            if(target==null)throw new MissingMethodException("OfficeBuildingAI.SimulationStepActive");
            patch=new Harmony(Id);
            patch.Patch(target,transpiler:new HarmonyMethod(typeof(Industry),"Rewrite"));
        }
        internal static void Install(){
            try {Apply();}
            catch(Exception e){UnityEngine.Debug.LogWarning("[ProductionControl] IT output disabled "+e);Remove();}
        }
        internal static void Remove(){
            if(patch!=null){patch.UnpatchAll(Id);patch=null;}
        }
    }
}
