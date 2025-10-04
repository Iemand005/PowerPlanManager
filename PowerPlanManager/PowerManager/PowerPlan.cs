using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerPlanManager
{
    internal class PowerPlan
    {
        public string Name { get; set; }
        public Guid Guid { get; set; }
        public bool IsActive { get; set; }
    }
}
