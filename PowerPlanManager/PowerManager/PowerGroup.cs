using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace PowerPlanManager
{
    internal class PowerGroup : PowerItem
    {
        public List<PowerOption> PowerOptions { get; private set; }

        public PowerGroup(RegistryKey settingKey) : base(settingKey)
        {
            PowerOptions = new List<PowerOption>();
            foreach (string subKeyName in settingKey.GetSubKeyNames())
            {
                RegistryKey optionKey = settingKey.OpenSubKey(subKeyName);
                PowerOption option = new PowerOption(optionKey);
                
                PowerOptions.Add(option);
            }
        }
    }
}
