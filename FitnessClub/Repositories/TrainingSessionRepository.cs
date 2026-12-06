namespace FitnessClub.Api.Repositories;

public class TrainingSessionRepository(IMongoClient c, IOptions<MongoDbSettings> s)
    : MongoRepository<TrainingSession>(c, s, "training_sessions"), ITrainingSessionRepository
{
    public async Task<bool> HasOverlapAsync(string trainerId, DateTime start, DateTime end)
    {
        var f = Builders<TrainingSession>.Filter;
        var filter = f.And(
            f.Eq(x => x.TrainerId, trainerId),
            f.Eq(x => x.Status, SessionStatus.Booked),
            f.Lt(x => x.StartTime, end),
            f.Gt(x => x.EndTime, start));
        return await Collection.Find(filter).AnyAsync();
    }
}
