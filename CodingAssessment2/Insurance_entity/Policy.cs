namespace Insurance_entity
{
    public class Policy
    {
        private int policyId;
        private string policyName;
        private double policyAmount;
        private int policyTenture;

        public Policy() { }

        public Policy(int policyId, string policyName, double policyAmount, int policyTenture)
        {
            this.policyId = policyId;
            this.policyName = policyName;
            this.policyAmount = policyAmount;
            this.policyTenture = policyTenture;
        }

        public int PolicyId { get; set; }
        public string PolicyName { get; set; }
        public double PolicyAmount { get; set; }
        public int PolicyTenture { get; set; }

        public override string ToString()
        {
            return $"Policy [PolicyId={policyId}, PolicyName={policyName}, PolicyAmount={policyAmount}, PolicyTenture={policyTenture}]";
        }
    }
}