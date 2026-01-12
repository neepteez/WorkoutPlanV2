using Spectre.Console;
using MiniDataManager.Models;
using MiniDataManager.Data;
using MiniDataManager.Services;

namespace MiniDataManager
{
    class Program
    {
        static void Main(string[] args)
        {
            var store = new DataStore<Workout>("workouts.json");
            var service = new WorkoutService(store);

            bool running = true;

            while (running)
            {
                Console.Clear();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]Träningslogg[/]")
                        .AddChoices(
                            "Visa pass",
                            "Lägg till pass",
                            "Sök pass",
                            "Ta bort pass",
                            "Avsluta"
                        ));

                switch (choice)
                {
                    case "Visa pass":
                        ShowWorkouts(service);
                        break;

                    case "Lägg till pass":
                        AddWorkout(service);
                        break;

                    case "Sök pass":
                        SearchWorkout(service);
                        break;

                    case "Ta bort pass":
                        RemoveWorkout(service);
                        break;

                    case "Avsluta":
                        running = false;
                        break;
                }
            }
        }

        // ======================
        // METHODS
        // ======================

        static void ShowWorkouts(WorkoutService service)
        {
            var workouts = service.GetAll();

            if (!workouts.Any())
            {
                AnsiConsole.MarkupLine("[red]Inga träningspass hittades[/]");
                Console.ReadKey();
                return;
            }

            var table = new Table();
            table.AddColumn("Övning");
            table.AddColumn("Set");
            table.AddColumn("Reps");
            table.AddColumn("Vikt");
            table.AddColumn("Datum");

            foreach (var w in workouts)
            {
                table.AddRow(
                    w.Exercise,
                    w.Sets.ToString(),
                    w.Reps.ToString(),
                    w.Weight.ToString(),
                    w.Date.ToShortDateString()
                );
            }

            AnsiConsole.Write(table);
            Console.ReadKey();
        }

        static void AddWorkout(WorkoutService service)
        {
            try
            {
                var exercise = AnsiConsole.Ask<string>("Övning:");
                var sets = AnsiConsole.Ask<int>("Antal set:");
                var reps = AnsiConsole.Ask<int>("Antal reps:");
                var weight = AnsiConsole.Ask<double>("Vikt (kg):");

                var workout = new Workout(exercise, sets, reps, weight, DateTime.Now);
                service.Add(workout);
            }
            catch
            {
                AnsiConsole.MarkupLine("[red]Felaktig input[/]");
                Console.ReadKey();
            }
        }

        static void SearchWorkout(WorkoutService service)
        {
            var term = AnsiConsole.Ask<string>("Sök övning:");
            var results = service.Search(term);

            if (!results.Any())
                AnsiConsole.MarkupLine("[red]Inga resultat hittades[/]");
            else
                foreach (var w in results)
                    AnsiConsole.MarkupLine(w.ToString());

            Console.ReadKey();
        }

        static void RemoveWorkout(WorkoutService service)
        {
            var workouts = service.GetAll();

            if (!workouts.Any())
            {
                AnsiConsole.MarkupLine("[red]Inga pass att ta bort[/]");
                Console.ReadKey();
                return;
            }

            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<Workout>()
                    .Title("Välj pass att ta bort")
                    .AddChoices(workouts));

            service.Remove(selected);
        }
    }
}
