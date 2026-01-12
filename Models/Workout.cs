namespace MiniDataManager.Models;

public class Workout
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Exercise { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public double Weight { get; set; }
    public DateTime Date { get; set; }

    public Workout(string exercise, int sets, int reps, double weight, DateTime date)
    {
        Exercise = exercise;
        Sets = sets;
        Reps = reps;
        Weight = weight;
        Date = date;
    }

    public override string ToString()
    {
        return $"{Exercise} – {Sets}x{Reps} @ {Weight}kg ({Date:yyyy-MM-dd})";
    }
}
