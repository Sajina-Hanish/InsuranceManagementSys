
using Insurance_entity;

namespace InsuranceManagementSystem.entity
{
    public class Claim
    {
        private int claimId;
        private string claimNumber;
        private DateTime dateFiled;
        private double claimAmount;
        private string status;
        private Policy policy;
        private Client client;

        public Claim() { }

        public Claim(int claimId, string claimNumber, DateTime dateFiled, double claimAmount, string status, Policy policy, Client client)
        {
            this.claimId = claimId;
            this.claimNumber = claimNumber;
            this.dateFiled = dateFiled;
            this.claimAmount = claimAmount;
            this.status = status;
            this.policy = policy;
            this.client = client;
        }

        public int ClaimId { get; set; }
        public string ClaimNumber { get; set; }
        public DateTime DateFiled { get; set; }
        public double ClaimAmount { get; set; }
        public string Status { get; set; }
        public Policy Policy { get; set; }
        public Client Client { get; set; }

        public override string ToString()
        {
            return $"Claim [ClaimId={claimId}, ClaimNumber={claimNumber}, DateFiled={dateFiled.ToShortDateString()}, ClaimAmount={claimAmount}, Status={status}, Policy=({policy}), Client=({client})]";
        }
    }
}