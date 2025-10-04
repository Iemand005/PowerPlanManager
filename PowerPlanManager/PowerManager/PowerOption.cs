using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerPlanManager
{
    internal class PowerOption : PowerItem
    {
        public int Attributes
        {
            get
            {
                return (int)SettingKey.GetValue("Attributes");
            }
            set
            {
                if (Attributes != null)
                {
                    SettingKey.SetValue("Attributes", value, RegistryValueKind.DWord);
                }
            }
        }

        public PowerOption(RegistryKey settingKey) : base(settingKey)
        {

        }
    }
}
