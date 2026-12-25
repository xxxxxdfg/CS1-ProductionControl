using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.IO;
using ICities;
using HarmonyLib;
using ProductionControl;
class Check {
    static void Assert(bool ok,string reason){if(!ok)throw new Exception(reason);}
    static T Make<T>() where T:class {return (T)FormatterServices.GetUninitializedObject(typeof(T));}
    static T AI<T>(ItemClass.SubService kind) where T:BuildingAI {
        var ai=Make<T>();
        ai.m_info=Make<BuildingInfo>();
        ai.m_info.m_class=Make<ItemClass>();
        ai.m_info.m_class.m_subService=kind;
        return ai;
    }
    static void Test(){
        Assert(Language.Chinese("zh-CN") && Language.Chinese("zh") && !Language.Chinese("de"),"locale");
        ProductionControl.Settings.configPath="offline.cfg";
        File.WriteAllLines(ProductionControl.Settings.configPath,new string[15]);
        ProductionControl.Settings.Load();
        foreach(int x in ProductionControl.Settings.Output)Assert(x==100,"default");
        Mod.Active=true;
        for(int round=0;round<2;round++){
            Commerce.Apply();Industry.Apply();Office.Apply();
            int n=0;
            foreach(var m in Harmony.GetAllPatchedMethods()){
                foreach(string owner in Harmony.GetPatchInfo(m).Owners){
                    if(!owner.StartsWith("io.github.xxxxxdfg.productioncontrol"))continue;
                    Assert(!m.DeclaringType.Name.Contains("Cargo"),"cargo hook");
                    ++n;
                }
            }
            Assert(n==6,"expected six distinct hooks, got "+n);
            var types=new[]{ItemClass.SubService.IndustrialGeneric,ItemClass.SubService.IndustrialFarming,ItemClass.SubService.IndustrialForestry,ItemClass.SubService.IndustrialOre,ItemClass.SubService.IndustrialOil,ItemClass.SubService.OfficeHightech};
            foreach(int pct in new[]{0,5,25,100,175,200,500}){
                for(int i=0;i<types.Length;i++){
                    int slot=i==5?8:i;
                    ProductionControl.Settings.Output[slot]=pct;
                    var ai=AI<OfficeBuildingAI>(types[i]);
                    Assert(Industry.Zoned(300,ai)==pct*3,"output "+slot);
                    Assert(Industry.Zoned(300,AI<OfficeBuildingAI>(ItemClass.SubService.OfficeGeneric))==300,"normal office");
                    ProductionControl.Settings.Output[slot]=100;
                }
                ProductionControl.Settings.Rates[0]=pct;
                Assert(Commerce.Remaining(110,100,AI<CommercialBuildingAI>(ItemClass.SubService.CommercialLow))==Math.Max(0,110-pct),"stock");
            }
            Office.Remove();Industry.Remove();Commerce.Remove();
        }
        Console.WriteLine("PASS six hooks, independent IT and industry, stock bounds, two patch cycles");
    }
    static int Main(){try{Test();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}
}

