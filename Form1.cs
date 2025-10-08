using System.Net;
using System.ServiceModel;
using TerminalInquiry.Models;
using TerminalService;

namespace TerminalInquiry
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnDriverInquiry_Click(object sender, EventArgs e)
        {
            Driver myDriver = new Driver();


            PermissiveCertificatePolicy.Enact("*");
            using (var client = new TRNServiceClient())
            {
                try
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = txtUserName.Text;
                        client.ClientCredentials.UserName.Password = txtPass.Text;
                    }
                    //تاریخ جاری سرور سازمان
                    PerisanDate serverdate = new PerisanDate(await client.GetRmtoCurrentDateAsync());

                    DriverInfo terminalDriver = await client.GetDriverByNational_IDAsync(txtDriverNationalCode.Text);
                    if (terminalDriver != null)
                    {

                        myDriver.Driver_NoKart = Convert.ToInt32(terminalDriver.CardNumber);
                        myDriver.NationalCode = terminalDriver.NationalId;

                        myDriver.ExportCityID = terminalDriver.BirthCityCode;
                        PersianDate d = terminalDriver.CardValidationDate; // تاریخ اعتبار کارت هوشمند
                        if (d != null)
                        {
                            myDriver.NoKartExpireDate = d.Year + "/" + (100 + (Int32)d.Month).ToString().Substring(1, 2) +
                                                   "/" + d.Day;
                        }

                        ///////// for pic online sazman

                        var nationalcode = txtDriverNationalCode.Text;

                        try
                        {
                            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                            WebClient webclient = new WebClient();




                            byte[] picdriver = webclient.DownloadData($"https://smartcard.rmto.ir/tto/webservice/get_img/{nationalcode},{txtUserName.Text},{txtPass.Text}");

                            if (picdriver != null)
                            {
                                myDriver.DriverPic = picdriver;

                                using (MemoryStream ms = new MemoryStream(picdriver))
                                {
                                    Image drvImg = new Bitmap(Image.FromStream(ms));
                                }

                            }
                        }
                        catch (Exception ex)
                        {


                        }

                        ////////////////////////////////
                        txtDriverName.Text = terminalDriver.Name + " " + terminalDriver.Family;
                            myDriver.Driver_NoKart = Convert.ToInt32(terminalDriver.CardNumber);
                        myDriver.certificateIssueCityID = terminalDriver.CertifcateIssueCityCode;
                        myDriver.certificateNumber = terminalDriver.CertifcateNumber;
                        myDriver.Lname = terminalDriver.Family;
                        myDriver.FatherName = terminalDriver.FatherName;
                        myDriver.IDNumber = terminalDriver.IdentifierNumber;
                        myDriver.Insurance_branch = terminalDriver.InsuranceBranch;
                        myDriver.InsuranceID = terminalDriver.InsuranceId;
                        myDriver.HasMistake = !terminalDriver.IsActive;
                        myDriver.Fname = terminalDriver.Name;
                        myDriver.InsuranceID = terminalDriver.InsuranceId;
                        myDriver.Insurance_branch = terminalDriver.InsuranceBranch;
                        myDriver.NationalCode = terminalDriver.NationalId;
                        myDriver.CardSalamatExpireDate = terminalDriver.TARIKH_ETEBAR_KART_SALAMAT;
                        //Driver.Mobile = driver.Mobile;
                        myDriver.LivingCityID = terminalDriver.BirthCityCode;

                        if (!terminalDriver.IsActive)
                        {
                            System.Windows.Forms.MessageBox.Show("راننده مورد نظر داراي تخلف با قطع خدمات می باشد ");

                        }


                        if (string.Compare(myDriver.CardSalamatExpireDate, serverdate.simpleDate().Replace("/", "")) < 0)
                        {
                            System.Windows.Forms.MessageBox.Show(
                                 string.Format(
                                         "تاریخ کارت سلامت راننده به پایان رسیده است"));
                        }
                        if (string.Compare(myDriver.NoKartExpireDate, serverdate.simpleDate()) < 0)
                        {
                            System.Windows.Forms.MessageBox.Show(
                                 string.Format(
                                         "تاریخ کارت سلامت راننده به پایان رسیده است"));
                        }
                    }
                    else
                    {
                        throw new Exception("راننده ای با این مشخصات یافت نشد");
                    }
                }
                catch (FaultException<AccessControlFault> ex)
                {
                    MessageBox.Show(ex.Message);

                }
                catch (FaultException<ServiceInternalFault> ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (FaultException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void btnInquiryVehicle_Click(object sender, EventArgs e)
        {
            Vehicle Vehicle = new Vehicle();
            PermissiveCertificatePolicy.Enact("*");
            using (var client = new TRNServiceClient())
            {
                try
                {
                    if (client.ClientCredentials != null)
                    {
                        client.ClientCredentials.UserName.UserName = txtUserName.Text;
                        client.ClientCredentials.UserName.Password = txtPass.Text;
                    }

                    //تاریخ جاری سرور سازمان
                    PerisanDate serverdate = new PerisanDate(await client.GetRmtoCurrentDateAsync());
                    FreighterInfo Freighter = await client.GetFreighterBySmartCardNoAsync(txtVehicle.Text);
                    int? plaqueTypeID;

                    if (Freighter != null)
                    {

                        Vehicle.Vehicle_NoKart = Convert.ToInt32(Freighter.CardNumber);


                        if (Freighter.PlaqueType != null)
                        {
                            if (Freighter.PlaqueType.Trim() != "I")
                            {
                                Vehicle.PlaqueNO = Freighter.PlaqueNumber;

                            }
                            else
                            {
                                Vehicle.PlaqueNO = Freighter.PlaqueNumber.Substring(3, 3) +
                                                   Freighter.PlaqueNumber.Substring(2, 1) +
                                                   Freighter.PlaqueNumber.Substring(0, 2);
                            }
                        }

                        txtPlaq.Text = Vehicle.PlaqueNO;
                        Vehicle.PlaqueSerial = Freighter.PlaqueSerialNumber;
                        Vehicle.VIN = Freighter.VINCode;

                        switch (Freighter.PlaqueType)
                        {
                            case "I":
                                plaqueTypeID = 1;
                                break;
                            case "O":
                                plaqueTypeID = 2;
                                break;
                            case "L":
                                plaqueTypeID = 3;
                                break;
                            case "N":
                                plaqueTypeID = 4;
                                break;

                            default:
                                plaqueTypeID = 1;
                                break;
                        }

                        Vehicle.PlaqueTypeID = plaqueTypeID;
                        Vehicle.MadeYear = Freighter.MadeYear;
                        Vehicle.HasMistake = !Freighter.IsActive;
                        Vehicle.VehicleTypeID = Freighter.LoadingTypeCode;
                        Vehicle.NoveGavahinameh = Freighter.NOVE_GAVAHINAMEH.Trim();
                        Vehicle.LoaderLinkType = Freighter.LOADER_LINK_TYPE.Trim();
                        Vehicle.NoveNavganBari = Freighter.NOVE_NAVGAN_BARI;

                        if (Freighter.TARIKH_ETEBAR_MOAYENE_FANI != null)
                        {
                            Vehicle.MaynehFanniExpireDate = Freighter.TARIKH_ETEBAR_MOAYENE_FANI.Substring(0, 4)
                                                            + "/" + Freighter.TARIKH_ETEBAR_MOAYENE_FANI.Substring(4, 2) +
                                                            "/"
                                                            + Freighter.TARIKH_ETEBAR_MOAYENE_FANI.Substring(6, 2);
                        }



                        if (!Freighter.IsActive)
                        {

                            System.Windows.Forms.MessageBox.Show(
                                string.Format("کامیون مورد نظر داراي تخلف با قطع خدمات می باشد "));

                        }

                    }




                    else
                    {

                        System.Windows.Forms.MessageBox.Show("کامیون با این مشخصات یافت نشد");
                    }
                }
                catch (FaultException<AccessControlFault> ex)
                {

                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }
                catch (FaultException<ServiceInternalFault> ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);

                }
                catch (FaultException ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);

                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);

                }
            }
        }
    }
}
