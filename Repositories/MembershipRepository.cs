using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    public class MembershipRepository : Repository<Membership>, IMembershipRepository
    {
        public MembershipRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Membership>> GetByStatusAsync(string status)
        {
            return await _context.Memberships
                .Where(m => m.Status == status) // Fixed: Changed 'status' to 'Status' to match the property name in the Membership class
                .ToListAsync();
        }
    }
}