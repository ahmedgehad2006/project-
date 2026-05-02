using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_2
{
    class AdvancedService : Service
    {
        public string Notes;

        public AdvancedService(int carId, ServiceType type, DateTime date, string notes)
            : base(carId, type, date,notes)
        {
            Notes = notes;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + "," + Notes;
        }
    }
}
