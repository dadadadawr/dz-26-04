using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_26_04
{
    public class Laptop : PersonalComputer
    {
        public double Weight { get; set; } // кг

        public Laptop(string model, double cpuFrequency, int ramSize, int hardDriveSize, double weight)
            : base(model, cpuFrequency, ramSize, hardDriveSize)
        {
            Weight = weight;
        }

        public new string Info()
        {
            return base.Info() + $", Вес: {Weight} кг";
        }
    }

}
