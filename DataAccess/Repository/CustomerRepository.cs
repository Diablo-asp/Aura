using DataAccess.Data;
using DataAccess.Repository.IRepository;
using Entities.Models;

namespace DataAccess.Repository
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context) 
        {
        }
    }
}
