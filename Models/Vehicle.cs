using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerminalInquiry.Models
{
    public class Vehicle
    {
        public int Vehicle_NoKart { get; set; }
        public string PlaqueNO { get; set; }
        public string PlaqueSerial { get; set; }
        public bool? HasMistake { get; set; }
        public string MistakDescriptoin { get; set; }
        public int? VehicleTypeID { get; set; }
        public int? ModelID { get; set; }
        public string EngineNO { get; set; }
        public string ChassisNO { get; set; }
        public string Shabrang { get; set; }
        public string Color { get; set; }
        public string VIN { get; set; }
        public int MadeYear { get; set; }
        public int? PlaqueTypeID { get; set; }
        public string MaynehFanniExpireDate { get; set; }
        public string BimehExpireDate { get; set; }
        public int? NVLocationID { get; set; }
        public int? maxWeight { get; set; }
        public string NoveGavahinameh { get; set; }
        public string LoaderLinkType { get; set; }
        public int? NoveNavganBari { get; set; }
        public int? DriverTypeID { get; set; }
        public string BimehNumber { get; set; }
        public string VeterinaryCode { get; set; }
        public int? YadakNokart { get; set; }
    }
}
