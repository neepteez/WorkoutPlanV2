using MiniDataManager.Data;
using MiniDataManager.Models;

namespace MiniDataManager.Services;

public class WorkoutService
{
    private readonly DataStore<Workout> store;

    public WorkoutService(DataStore<Workout> store)
    {
        this.store = store;
    }

    public List<Workout> GetAll() =>
        store.GetAll()
             .OrderByDescending(w => w.Date)
             .ToList();

    public List<Workout> Search(string exercise) =>
        store.GetAll()
             .Where(w => w.Exercise.Contains(exercise, StringComparison.OrdinalIgnoreCase))
             .ToList();

    public void Add(Workout workout) => store.Add(workout);

    public void Remove(Workout workout) => store.Remove(workout);
}
