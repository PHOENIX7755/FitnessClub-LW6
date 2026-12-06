namespace FitnessClub.Api.Repositories;

public interface ITrainingSessionRepository : IRepository<TrainingSession>
{
    /// <summary>Чи має тренер активне (Booked) заняття, що перетинається з [start, end).</summary>
    Task<bool> HasOverlapAsync(string trainerId, DateTime start, DateTime end);
}
