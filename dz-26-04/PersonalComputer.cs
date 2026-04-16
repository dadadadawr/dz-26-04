using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_26_04
{
    public class PersonalComputer
    {
        public string Model { get; set; }
        public double CpuFrequency { get; set; } // ГГц
        public int RamSize { get; set; } // ГБ
        public int HardDriveSize { get; set; } // ГБ

        public PersonalComputer(string model, double cpuFrequency, int ramSize, int hardDriveSize)
        {
            Model = model;
            CpuFrequency = cpuFrequency;
            RamSize = ramSize;
            HardDriveSize = hardDriveSize;
        }

        public string Info()
        {
            return $"ПК: {Model}, Процессор: {CpuFrequency} ГГц, ОЗУ: {RamSize} ГБ, HDD: {HardDriveSize} ГБ";
        }
    }

}
