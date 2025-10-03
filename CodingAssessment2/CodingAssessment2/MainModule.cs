using Insurance_dao;
using Insurance_entity;
using Insurance_exception;

namespace CodingAssessment2
{
    class MainModule
    {
        static void Main(string[] args)
        {
            IPolicyService policyService = new InsuranceServiceImpl();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Insurance Management System Menu ===");
                Console.WriteLine("1. Create a Policy");
                Console.WriteLine("2. Get a Policy");
                Console.WriteLine("3. List All Policies");
                Console.WriteLine("4. Update a Policy");
                Console.WriteLine("5. Delete a Policy");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your option: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter Policy Id: ");
                            int createId = int.Parse(Console.ReadLine());
                            Console.Write("Enter Policy Name: ");
                            string createName = Console.ReadLine();
                            Console.Write("Enter Policy Amount: ");
                            double createAmount = double.Parse(Console.ReadLine());
                            Console.Write("Enter Policy Tenure: ");
                            int createTenure = int.Parse(Console.ReadLine());
                            Policy newPolicy = new Policy(createId, createName, createAmount, createTenure);
                            policyService.CreatePolicy(newPolicy);
                            break;

                        case "2":
                            Console.Write("Enter Policy Id: ");
                            int getId = int.Parse(Console.ReadLine());
                            Policy policy = policyService.GetPolicy(getId);
                            Console.WriteLine("Policy Details: " + policy);
                            break;

                        case "3":
                            var policies = policyService.GetAllPolicies();
                            Console.WriteLine("List of All Policies:");
                            foreach (var p in policies)
                            {
                                Console.WriteLine(p);
                            }
                            break;

                        case "4":
                            Console.Write("Enter Policy Id to update: ");
                            int updateId = int.Parse(Console.ReadLine());
                            Console.Write("Enter new Policy Name: ");
                            string updateName = Console.ReadLine();
                            Console.Write("Enter new Policy Amount: ");
                            double updateAmount = double.Parse(Console.ReadLine());
                            Console.Write("Enter new Policy Tenure: ");
                            int updateTenure = int.Parse(Console.ReadLine());
                            Policy updatedPolicy = new Policy(updateId, updateName, updateAmount, updateTenure);
                            policyService.UpdatePolicy(updatedPolicy);
                            break;

                        case "5":
                            Console.Write("Enter Policy Id to delete: ");
                            int deleteId = int.Parse(Console.ReadLine());
                            policyService.DeletePolicy(deleteId);
                            break;

                        case "6":
                            exit = true;
                            Console.WriteLine("Exiting the application.");
                            break;

                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
                catch (PolicyNotFoundException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
