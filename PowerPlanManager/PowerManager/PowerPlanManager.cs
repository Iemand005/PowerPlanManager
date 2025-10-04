using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using PowerPlanManager;

namespace PowerPlanManager
{
    internal class PowerManager
    {
        public List<PowerPlan> PowerPlans { get; private set; }

        private const string PowerRegistryPath = @"SYSTEM\CurrentControlSet\Control\Power";

        public List<PowerGroup> GetPowerOptions()
        {
            List<PowerGroup> options = new List<PowerGroup>();

            RegistryKey power = Registry.LocalMachine.OpenSubKey(PowerRegistryPath);

            RegistryKey powerSettings = power.OpenSubKey("PowerSettings");

            foreach (string subKeyName in powerSettings.GetSubKeyNames())
            {
                RegistryKey settingKey = powerSettings.OpenSubKey(subKeyName);
                string name = (string)settingKey.GetValue("FriendlyName");
                string description = (string)settingKey.GetValue("Description");
                PowerGroup option = new PowerGroup(settingKey);
                options.Add(option);
            }

            return options;
        }
    }
}
