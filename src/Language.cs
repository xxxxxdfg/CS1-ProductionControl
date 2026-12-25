using System;
using ColossalFramework;
using ColossalFramework.Globalization;

namespace ProductionControl {
    internal static class Language {
        internal static bool Chinese(string code) {
            return !String.IsNullOrEmpty(code) &&
                (code.StartsWith("zh",StringComparison.OrdinalIgnoreCase) ||
                 code.Equals("chinese",StringComparison.OrdinalIgnoreCase) ||
                 code.Equals("schinese",StringComparison.OrdinalIgnoreCase) ||
                 code.Equals("tchinese",StringComparison.OrdinalIgnoreCase));
        }
        internal static string Pick(string en,string zh) {
            try {
                if(Chinese(LocaleManager.instance.language))
                    return zh;
            } catch(Exception) { }
            return en;
        }
    }
}

