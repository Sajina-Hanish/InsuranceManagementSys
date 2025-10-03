using System;
using Insurance_entity;

namespace Insurance_entity
{
    public class Payment
    {
        private int paymentId;
        private DateTime paymentDate;
        private double paymentAmount;
        private Client client;

        public Payment() { }

        public Payment(int paymentId, DateTime paymentDate, double paymentAmount, Client client)
        {
            this.paymentId = paymentId;
            this.paymentDate = paymentDate;
            this.paymentAmount = paymentAmount;
            this.client = client;
        }

        public int PaymentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public double PaymentAmount { get; set; }
        public Client Client { get; set; }

        public override string ToString()
        {
            return $"Payment [PaymentId={paymentId}, PaymentDate={paymentDate.ToShortDateString()}, PaymentAmount={paymentAmount}, Client=({client})]";
        }
    }
}