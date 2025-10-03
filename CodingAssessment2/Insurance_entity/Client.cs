namespace Insurance_entity
{
    public class Client
    {
        private int clientId;
        private string clientName;
        private string contactInfo;
        private Policy policy;

        public Client() { }

        public Client(int clientId, string clientName, string contactInfo, Policy policy)
        {
            this.clientId = clientId;
            this.clientName = clientName;
            this.contactInfo = contactInfo;
            this.policy = policy;
        }

        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string ContactInfo { get; set; }
        public Policy Policy { get; set; }

        public override string ToString()
        {
            return $"Client [ClientId={clientId}, ClientName={clientName}, ContactInfo={contactInfo}, Policy=({policy})]";
        }
    }
}