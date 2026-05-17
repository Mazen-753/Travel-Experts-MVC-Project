using Microsoft.EntityFrameworkCore;
using TravelExperts.Repository.Domain;

namespace TravelExperts.Models.DataManager
{
    public class CustomerProfileManager
    {
        private readonly TravelExpertsContext _context;
        public CustomerProfileManager(TravelExpertsContext context)
        {
            _context = context;
        }

        public Customers Find(int id)
        {
            var customer = _context.Customers
                .Include(agt => agt.Agent)
                .SingleOrDefault(ast => ast.CustomerId == id);
            return customer; 
        }

        public async Task<bool> Add(Customers newCust)
        {
            bool isAdded = false; 
            var context = _context.Customers.Add(newCust);
            try
            {
                int i = await _context.SaveChangesAsync();
                if (i > 0)
                    isAdded = true;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return isAdded;
        }

        public async Task<Customers> CompareLogin(string username, string password)
        {
            var cust = _context.Customers.SingleOrDefault(c => c.Username == username);
            if (cust == null)
                return null;
            if (cust.Password == password)
                return cust;
            else
                return null;
        }
    }
}
