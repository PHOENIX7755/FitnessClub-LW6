namespace FitnessClub.Api.Repositories;

public class TrainerRepository(IMongoClient c, IOptions<MongoDbSettings> s)
    : MongoRepository<Trainer>(c, s, "trainers"), ITrainerRepository;
