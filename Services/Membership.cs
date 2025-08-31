using FitnessTracker.Models;
using FitnessTracker.Repositories;

namespace FitnessTracker.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;

        public MembershipService(IMembershipRepository membershipRepository)
        {
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<Membership>> GetAllAsync()
        {
            return await _membershipRepository.GetAllAsync();
        }

        public async Task<Membership> GetByIdAsync(int id)
        {
            return await _membershipRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Membership>> GetByStatusAsync(string status)
        {
            return await _membershipRepository.GetByStatusAsync(status);
        }

        public async Task CreateAsync(Membership membership)
        {
            if (string.IsNullOrEmpty(membership.Name)) // Fixed property name to 'Name'  
                throw new ArgumentException("Membership name is required.");
            await _membershipRepository.AddAsync(membership);
        }

        public async Task UpdateAsync(Membership membership)
        {
            await _membershipRepository.UpdateAsync(membership);
        }

        public async Task DeleteAsync(int id)
        {
            await _membershipRepository.DeleteAsync(id);
        }
    }
}