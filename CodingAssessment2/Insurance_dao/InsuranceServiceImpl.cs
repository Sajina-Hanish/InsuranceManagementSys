using Insurance_entity;
using Insurance_exception;


namespace Insurance_dao
{
    public class InsuranceServiceImpl : IPolicyService
    {
        private Dictionary<int, Policy> policyDb = new Dictionary<int, Policy>();

        public bool CreatePolicy(Policy policy)
        {
            if (policyDb.ContainsKey(policy.PolicyId))
            {
                Console.WriteLine("Policy already exists with this ID.");
                return false;
            }
            policyDb.Add(policy.PolicyId, policy);
            Console.WriteLine("Policy created successfully.");
            return true;
        }

        public Policy GetPolicy(int policyId)
        {
            if (!policyDb.ContainsKey(policyId))
            {
                throw new PolicyNotFoundException($"Policy with ID {policyId} not found.");
            }
            return policyDb[policyId];
        }

        public IList<Policy> GetAllPolicies()
        {
            return new List<Policy>(policyDb.Values);
        }

        public bool UpdatePolicy(Policy policy)
        {
            if (!policyDb.ContainsKey(policy.PolicyId))
            {
                throw new PolicyNotFoundException($"Policy with ID {policy.PolicyId} not found.");
            }
            policyDb[policy.PolicyId] = policy;
            Console.WriteLine("Policy updated successfully.");
            return true;
        }

        public bool DeletePolicy(int policyId)
        {
            if (!policyDb.ContainsKey(policyId))
            {
                throw new PolicyNotFoundException($"Policy with ID {policyId} not found.");
            }
            policyDb.Remove(policyId);
            Console.WriteLine("Policy deleted successfully.");
            return true;
        }
    }
}
