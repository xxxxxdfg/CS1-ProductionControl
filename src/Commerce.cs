using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
namespace ProductionControl {
 internal static class Commerce {
    const string Id="io.github.xxxxxdfg.productioncontrol.commerce";
    static Harmony patch;
    [ThreadStatic] static int[] carry=null;
    internal static MethodInfo Target() {
        return typeof(CommercialBuildingAI).GetMethod("SimulationStepActive",BindingFlags.Instance|BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.NonPublic);
    }
    internal static void Apply() {
        if(patch!=null) return;
        patch=new Harmony(Id);
        patch.Patch(Target(),null,null,new HarmonyMethod(typeof(Commerce),"Rewrite"));
    }
    internal static void Install() {
        try { Apply(); Debug.Log("[ProductionControl] Commercial consumption ready"); }
        catch(Exception e){ Debug.LogError("[ProductionControl] Commercial patch unavailable: "+e); Remove(); }
    }
    internal static void Remove() {
        if(patch!=null) { patch.UnpatchAll(Id); patch=null; }
    }
    static bool Calls(CodeInstruction x,string name) {
        MethodInfo method=x.operand as MethodInfo;
        return (x.opcode==OpCodes.Callvirt || x.opcode==OpCodes.Call) && method!=null &&
            method.DeclaringType==typeof(CommercialBuildingAI) && method.Name==name;
    }
    internal static IEnumerable<CodeInstruction> Rewrite(IEnumerable<CodeInstruction> instructions) {
        var code=new List<CodeInstruction>(instructions);
        int hit=-1;
        for(int i=2;i+2<code.Count;i++) {
            if(code[i].opcode!=OpCodes.Sub || !Calls(code[i-2],"GetGoodsAmount") ||
               !code[i-1].opcode.Name.StartsWith("ldloc") || code[i+1].opcode!=OpCodes.Conv_U2 ||
               !Calls(code[i+2],"SetGoodsAmount")) continue;
            if(hit>=0) throw new InvalidOperationException("Ambiguous goods subtraction");
            hit=i;
        }
        if(hit<0) throw new InvalidOperationException("Goods subtraction missing");
        // Replace only stock - used. Keep the local used for retail production untouched.
        code[hit].opcode=OpCodes.Ldarg_0;
        code.Insert(hit+1,new CodeInstruction(OpCodes.Call,typeof(Commerce).GetMethod("Remaining",BindingFlags.Public|BindingFlags.Static)));
        return code;
    }
    public static int Remaining(int stock,int used,CommercialBuildingAI ai) {
        if(!Mod.Active || ReferenceEquals(ai.m_info,null) || ReferenceEquals(ai.m_info.m_class,null)) return stock-used;
        int k;
        switch(ai.m_info.m_class.m_subService) {
            case ItemClass.SubService.CommercialLow:k=0;break;
            case ItemClass.SubService.CommercialHigh:k=1;break;
            case ItemClass.SubService.CommercialTourist:k=2;break;
            case ItemClass.SubService.CommercialLeisure:k=3;break;
            case ItemClass.SubService.CommercialEco:k=4;break;
            case ItemClass.SubService.CommercialWallToWall:k=5;break;
            default:return stock-used;
        }
        int rate=Settings.Rates[k];
        if(rate==100 || rate==0) return rate==100 ? stock-used : stock;
        // Pool fractions per worker and zone without sharing mutable counters.
        if(carry==null) carry=new int[6];
        int scaled=used*rate+carry[k];
        carry[k]=scaled%100;
        return Math.Max(0,stock-scaled/100);
    }
 }
}
