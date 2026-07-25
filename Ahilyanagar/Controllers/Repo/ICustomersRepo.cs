using Ahilyanagar.Model;

namespace Ahilyanagar.Controllers.Repo
{
    public interface ICustomersRepo
    {
        IEnumerable<Customers> GetAllCustomers();

        Customers GetbySrNo (int  SrNo);
        void AddCustomer(Customers customer);
        void UpdateCustomer(Customers customer);
        void deleteCustomer(int SrNo);
    }
}
