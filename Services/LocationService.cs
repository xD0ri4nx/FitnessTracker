using FitnessTracker.Models;
using FitnessTracker.Repositories;

namespace FitnessTracker.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<IEnumerable<Location>> GetAllAsync()
        {
            return await _locationRepository.GetAllAsync();
        }

        public async Task<Location> GetByIdAsync(int id)
        {
            return await _locationRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Location>> GetByUserIdAsync(int userId)
        {
            return await _locationRepository.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<Location>> GetByMembershipIdAsync(int membershipId)
        {
            return await _locationRepository.GetByMembershipIdAsync(membershipId);
        }

        public async Task CreateAsync(Location location)
        {
            if (string.IsNullOrEmpty(location.Address)) // Fixed typo: changed 'adress' to 'Address'
                throw new ArgumentException("Address is required.");
            await _locationRepository.AddAsync(location);
        }

        public async Task UpdateAsync(Location location)
        {
            await _locationRepository.UpdateAsync(location);
        }

        public async Task DeleteAsync(int id)
        {
            await _locationRepository.DeleteAsync(id);
        }
    }
}