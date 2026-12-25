using System;
using System.IO;
using ICities;
using UnityEngine;
using ColossalFramework.UI;
namespace ProductionControl {
 internal static class Settings {
    internal static readonly int[] Rates={100,100,100,100,100,100};
    internal static readonly int[] Output={100,100,100,100,100,100,100,100,100};
    internal static string configPath;
    static string FileName {get{return configPath ?? Path.Combine(ColossalFramework.IO.DataLocation.localApplicationData,"ProductionControl.cfg");}}
    static bool loaded;
    internal static void Load(){
        if(loaded)return;
        loaded=true;
        try {
            if(!File.Exists(FileName))return;
            string[] a=File.ReadAllLines(FileName);
            if(a.Length!=Rates.Length+Output.Length)return;
            for(int i=0;i<a.Length;i++){
                int v;
                if(!int.TryParse(a[i],out v)||v<0||v>500||v%5!=0)continue;
                if(i<Rates.Length)Rates[i]=v;
                else Output[i-Rates.Length]=v;
            }
        }catch(Exception ex){Debug.LogWarning("[ProductionControl] "+ex.Message);}
    }
    static void Save(){
        try {
            string[] a=new string[Rates.Length+Output.Length];
            for(int i=0;i<a.Length;i++)a[i]=(i<Rates.Length?Rates[i]:Output[i-Rates.Length]).ToString();
            File.WriteAllLines(FileName,a);
        }catch(Exception ex){Debug.LogWarning("[ProductionControl] "+ex.Message);}
    }
    internal static void Menu(UIHelperBase helper){
        Load();
        Group(helper.AddGroup(Language.Pick("Commercial stock consumption - all saves","商业库存消耗 · 所有存档")),new[]{Language.Pick("Low density","低密度商业"),Language.Pick("High density","高密度商业"),Language.Pick("Tourism","旅游特区"),Language.Pick("Leisure","休闲特区"),Language.Pick("Organic and local produce","有机和本地农产品"),Language.Pick("Wall-to-wall","连排商业")},Rates,25);
        Group(helper.AddGroup(Language.Pick("Industry and IT output - all saves","工业及信息办公区产量 · 所有存档")),new[]{Language.Pick("Generic industry","普通工业"),Language.Pick("Farming","农业"),Language.Pick("Forestry","林业"),Language.Pick("Ore","矿业"),Language.Pick("Oil","石油工业"),Language.Pick("DLC extractors","DLC 采掘设施"),Language.Pick("DLC processors","DLC 加工设施"),Language.Pick("DLC unique factories","DLC 独特工厂"),Language.Pick("IT Cluster","信息技术办公区")},Output,200);
    }
    static void Group(UIHelperBase group,string[] names,int[] rates,int quick){
        var sliders=new UISlider[rates.Length];
        var labels=new UILabel[rates.Length];
        bool batch=false;
        foreach(int value in new[]{quick,100}){
            int preset=value;
            group.AddButton(value==100?Language.Pick("Reset group to 100%","本组恢复至 100%"):Language.Pick("Set group to ","本组全部设为 ")+value+"%",delegate {
                batch=true;
                try {
                    for(int j=0;j<rates.Length;j++){
                        rates[j]=preset;
                        if(!ReferenceEquals(sliders[j],null)) sliders[j].value=preset;
                        if(!ReferenceEquals(labels[j],null)) labels[j].text=names[j]+"    "+preset+"%";
                    }
                } finally {batch=false;}
                Save();
            });
        }
        for(int n=0;n<rates.Length;n++){
            int i=n;
            sliders[i]=group.AddSlider(names[i]+"    "+rates[i]+"%",0,500,5,rates[i],delegate(float val){
                rates[i]=(int)Math.Round(val);
                if(!ReferenceEquals(labels[i],null)) labels[i].text=names[i]+"    "+rates[i]+"%";
                if(!batch) Save();
            }) as UISlider;
            if(!ReferenceEquals(sliders[i],null)) labels[i]=sliders[i].parent.Find<UILabel>("Label");
        }
    }
 }
}