using FitnessTracker.Models;

namespace FitnessTracker.Repositories
{
    public interface IExerciseRepository : IRepository<Exercise>
    {
        Task<IEnumerable<Exercise>> GetByEquipmentAsync(string equipment);
    }
}