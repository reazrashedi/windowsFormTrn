using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerminalInquiry.Models
{
    public class Driver
    {
        public long Id { get; set; }
        public int Driver_NoKart { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public string FatherName { get; set; }
        public string NationalCode { get; set; }
        public string BirthDate { get; set; }
        public string HomeTel { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public string PostCode { get; set; }
        public string IDNumber { get; set; }
        public string SNIDNumber { get; set; }
        public int? ExportCityID { get; set; }
        public int? LivingCityID { get; set; }
        public byte[] DriverPic { get; set; }
        public byte? JobHistory { get; set; }
        public bool? HasMistake { get; set; }
        public string MistakeDescription { get; set; }
        public string certificateNumber { get; set; }
        public string CardValidationDate { get; set; }
        public string CardSalamatExpireDate { get; set; }
        public string DateExportDLicence { get; set; }
        public int? certificateIssueCityID { get; set; }
        public string Insurance_branch { get; set; }
        public string InsuranceID { get; set; }
        public string NoKartExpireDate { get; set; }

        public string NoveGavahinameh { get; set; }
        public string DriverType { get; set; }
        public string DepositId { get; set; }
        public string CompanyAccountNumber { get; set; }
        public string AccountNumber { get; set; }
    }
}
