using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PowerPlanManager
{
    internal class PowerItem
    {
        public RegistryKey SettingKey { get; private set; }

        public string Name
        {
            get
            {
                return ParseString(SettingKey.GetValue("FriendlyName"));
            }
        }

        public string Description
        {
            get
            {
                return ParseString(SettingKey.GetValue("Description"));
            }
        }

        internal string ParseString(object value)
        {
            try
            {
                if (value != null && value is string stringValue)
                {
                    string[] items = stringValue.Split(';');
                    if (items.Length > 1)
                        return items[1];
                    else
                    {
                        items = stringValue.Split(',');
                        return items.Length == 1 ? items[0] : items.Length > 2 ? items[2] : $"{items[0]},{items[1]}";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Write("Ai caramba", ex.Message);
            }
            return "";
        }

        public PowerItem(RegistryKey settingKey)
        {
            this.SettingKey = settingKey;
        }
    }
}
