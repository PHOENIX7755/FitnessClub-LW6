namespace FitnessClub.Api.Repositories;

public class MembershipRepository(IMongoClient c, IOptions<MongoDbSettings> s)
    : MongoRepository<ClientMembership>(c, s, "client_memberships"), IMembershipRepository;
