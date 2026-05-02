using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_2
{
    class Car
    {
        public int Id;
        public string OwnerName;
        public string Model;
        public int Year;

        public Car(int id, string ownerName, string model, int year)
        {
            Id = id;
            OwnerName = ownerName;
            Model = model;
            Year = year;
        }

        public override string ToString()
        {
            return Id + "," + OwnerName + "," + Model + "," + Year;
        }
    }
}

