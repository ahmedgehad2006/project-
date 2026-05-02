using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_2
{
    class Service
    {
        public int CarId;
        public ServiceType Type;
        public DateTime ServiceDate;
        public string Notes;

        public Service(int carId, ServiceType type, DateTime date, string notes)

        {
            CarId = carId;
            Type = type;
            ServiceDate = date;
            Notes = notes;
        }

        public virtual string GetInfo()
        {
            return CarId + "," + Type + "," + ServiceDate.ToShortDateString();
        }
    }
}
