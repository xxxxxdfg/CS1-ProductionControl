using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
namespace ProductionControl {
 internal static class Industry {
    const string Id="io.github.xxxxxdfg.productioncontrol.industry";
    static Harmony patch;
    static readonly Type[] Owners={typeof(IndustrialBuildingAI),typeof(IndustrialExtractorAI),typeof(ExtractingFacilityAI),typeof(ProcessingFacilityAI)};
    internal static void Apply(){
        if(patch!=null) return;
        patch=new Harmony(Id);
        foreach(Type owner in Owners){
            bool zoned=owner==typeof(IndustrialBuildingAI) || owner==typeof(IndustrialExtractorAI);
            var method=owner.GetMethod(zoned?"SimulationStepActive":"ProduceGoods",BindingFlags.Instance|BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.NonPublic);
            if(zoned) patch.Patch(method,null,null,new HarmonyMethod(typeof(Industry),"Rewrite"));
            else patch.Patch(method,new HarmonyMethod(typeof(Industry),"Facility"));
        }
    }
    internal static void Install(){
        try {Apply(); Debug.Log("[ProductionControl] Industry ready");}
        catch(Exception e){Debug.LogError("[ProductionControl] Industry disabled: "+e);Remove();}
    }
    internal static void Remove(){if(patch!=null){patch.UnpatchAll(Id);patch=null;}}
    static int Scale(int amount,int slot){
        int percent=Settings.Output[slot];
        if(percent==100 || amount<=0) return amount;
        return (int)Math.Min(int.MaxValue,((long)amount*percent+50)/100);
    }
    public static int Zoned(int product,BuildingAI ai){
        if(!Mod.Active || ReferenceEquals(ai.m_info,null) || ReferenceEquals(ai.m_info.m_class,null)) return product;
        switch(ai.m_info.m_class.m_subService){
            case ItemClass.SubService.OfficeHightech:return Scale(product,8);
            case ItemClass.SubService.IndustrialGeneric:return Scale(product,0);
            case ItemClass.SubService.IndustrialFarming:return Scale(product,1);
            case ItemClass.SubService.IndustrialForestry:return Scale(product,2);
            case ItemClass.SubService.IndustrialOre:return Scale(product,3);
            case ItemClass.SubService.IndustrialOil:return Scale(product,4);
            default:return product;
        }
    }
    static void Facility(IndustryBuildingAI __instance,ref int finalProductionRate){
        if(!Mod.Active) return;
        if(__instance is UniqueFactoryAI){ finalProductionRate=Scale(finalProductionRate,7);return; }
        switch(__instance.m_industryType){
            case DistrictPark.ParkType.Farming:case DistrictPark.ParkType.Forestry:
            case DistrictPark.ParkType.Ore:case DistrictPark.ParkType.Oil:
            case DistrictPark.ParkType.Industry:
                finalProductionRate=Scale(finalProductionRate,__instance is ExtractingFacilityAI ? 5 : 6);
                break;
        }
    }
    // Scale capacity * operating rate before rounding and resource/space clamps.
    // Do not change CalculateProductionCapacity itself: it also sets inventory limits.
    static IEnumerable<CodeInstruction> Rewrite(IEnumerable<CodeInstruction> instructions,MethodBase __originalMethod){
        var code=new List<CodeInstruction>(instructions);
        bool extract=__originalMethod.DeclaringType==typeof(IndustrialExtractorAI);
        int found=-1;
        for(int i=4;i+4<code.Count;i++){
            if(code[i].opcode!=OpCodes.Mul || !code[i-1].opcode.Name.StartsWith("ldloc") ||
               !code[i-2].opcode.Name.StartsWith("ldloc") || !code[i-3].opcode.Name.StartsWith("stloc")) continue;
            var max=code[i-4].operand as MethodInfo;
            if(max==null || max.Name!="Max")continue;
            if(extract){
                var field=code[i+2].operand as FieldInfo;
                if(field==null || field.Name!="m_randomizer" || !object.Equals(code[i+3].operand,1000)) continue;
            } else if(code[i+1].opcode!=OpCodes.Ldc_I4_S || Convert.ToInt32(code[i+1].operand)!=9 ||
                      code[i+2].opcode!=OpCodes.Add || Convert.ToInt32(code[i+3].operand)!=10 || code[i+4].opcode!=OpCodes.Div) continue;
            if(found>=0) throw new InvalidOperationException("Ambiguous industrial production");
            found=i;
        }
        if(found<0) throw new InvalidOperationException("Industrial production not found: "+__originalMethod);
        code.Insert(found+1,new CodeInstruction(OpCodes.Ldarg_0));
        code.Insert(found+2,new CodeInstruction(OpCodes.Call,typeof(Industry).GetMethod("Zoned")));
        return code;
    }
 }
}
