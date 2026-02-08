using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricityBill
{
    internal class Customer
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public double UnitsConsumed { get; set; }

        private double billcharge;
        private double surcharge;
        public double unitsper;
        public double Surchargeamount
        {
            get
            {
                return surcharge;
            }
        }
        public double BillCharge
        {
            get
            {
                return billcharge;
            }
        }
        private double billchargepost;
        public double BillChargepost
        {
            get
            {
                return billchargepost;
            }
        }


        public Customer()
        {

        }


        public void ElectricityBill()
        {
            if (UnitsConsumed <= 199)
            {
                unitsper = 1.2;
                billcharge = UnitsConsumed * (unitsper);

            }
            if (UnitsConsumed >= 200 && UnitsConsumed < 400)
            {
                billcharge = UnitsConsumed * (unitsper);
            }
            if (UnitsConsumed >= 400 && UnitsConsumed <= 600)
            {
                unitsper = 1.8;
                billcharge = UnitsConsumed * (unitsper);
            }
            if (UnitsConsumed >= 600)
            {
                unitsper = 2.00;
                billcharge = UnitsConsumed * (unitsper);
            }

        }


        public void Surcharge()
        {

            if (billcharge > 400)
            {
                surcharge = billcharge * .15;
                billchargepost = surcharge + billcharge;
            }

        }
    }
}

        
           

