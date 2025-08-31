using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessTracker.Repositories
{
    /// <summary>
    /// Repository for managing ApplicationUser entities
    /// </summary>
    public class UserRepository : Repository<ApplicationUser, string>, IUserRepository
    {
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ApplicationDbContext context, ILogger<UserRepository> logger) 
            : base(context)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves a user by their email address
        /// </summary>
        /// <param name="email">The email address to search for</param>
        /// <returns>The user if found</returns>
        /// <exception cref="ArgumentException">Thrown when email is null or empty</exception>
        /// <exception cref="KeyNotFoundException">Thrown when user is not found</exception>
        public async Task<ApplicationUser> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email cannot be null or empty", nameof(email));
            }

            try
            {
                var user = await _context.Users
                    .Include(u => u.Membership)
                    .Include(u => u.Locations)
                    .Include(u => u.Workouts)
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    throw new KeyNotFoundException($"User with email {email} not found");
                }

                return user;
            }
            catch (Exception ex) when (ex is not KeyNotFoundException)
            {
                _logger.LogError(ex, "Error retrieving user by email {Email}", email);
                throw;
            }
        }

        /// <summary>
        /// Retrieves users by their membership ID
        /// </summary>
        /// <param name="membershipId">The membership ID to search for</param>
        /// <returns>A collection of users with the specified membership ID</returns>
        public async Task<IEnumerable<ApplicationUser>> GetByMembershipIdAsync(int membershipId)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Membership)
                    .Include(u => u.Locations)
                    .Include(u => u.Workouts)
                    .Where(u => u.MembershipId == membershipId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users by membership ID {MembershipId}", membershipId);
                throw;
            }
        }

        /// <summary>
        /// Retrieves all users with their related data
        /// </summary>
        /// <returns>A list of users with their related data</returns>
        public async Task<IEnumerable<ApplicationUser>> GetAllWithDetailsAsync()
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Membership)
                    .Include(u => u.Locations)
                    .Include(u => u.Workouts)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all users with details");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a user by their ID with all related data
        /// </summary>
        /// <param name="id">The user ID to search for</param>
        /// <returns>The user if found</returns>
        /// <exception cref="ArgumentException">Thrown when id is null or empty</exception>
        /// <exception cref="KeyNotFoundException">Thrown when user is not found</exception>
        public async Task<ApplicationUser> GetByIdWithDetailsAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("User ID cannot be null or empty", nameof(id));
            }

            try
            {
                var user = await _context.Users
                    .Include(u => u.Membership)
                    .Include(u => u.Locations)
                    .Include(u => u.Workouts)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    throw new KeyNotFoundException($"User with ID {id} not found");
                }

                return user;
            }
            catch (Exception ex) when (ex is not KeyNotFoundException)
            {
                _logger.LogError(ex, "Error retrieving user by ID {UserId}", id);
                throw;
            }
        }

        /// <summary>
        /// Retrieves a user by their ID
        /// </summary>
        /// <param name="id">The user ID to search for</param>
        /// <returns>The user if found</returns>
        /// <exception cref="ArgumentException">Thrown when id is null or empty</exception>
        /// <exception cref="KeyNotFoundException">Thrown when user is not found</exception>
        public override async Task<ApplicationUser> GetByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("User ID cannot be null or empty", nameof(id));
            }

            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    throw new KeyNotFoundException($"User with ID {id} not found");
                }

                return user;
            }
            catch (Exception ex) when (ex is not KeyNotFoundException)
            {
                _logger.LogError(ex, "Error retrieving user by ID {UserId}", id);
                throw;
            }
        }

        /// <summary>
        /// Deletes a user by their ID
        /// </summary>
        /// <param name="id">The user ID to delete</param>
        /// <exception cref="ArgumentException">Thrown when id is null or empty</exception>
        /// <exception cref="KeyNotFoundException">Thrown when user is not found</exception>
        public override async Task DeleteAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("User ID cannot be null or empty", nameof(id));
            }

            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    throw new KeyNotFoundException($"User with ID {id} not found");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (ex is not KeyNotFoundException)
            {
                _logger.LogError(ex, "Error deleting user with ID {UserId}", id);
                throw;
            }
        }
    }
}