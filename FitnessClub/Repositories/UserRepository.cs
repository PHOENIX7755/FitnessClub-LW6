namespace FitnessClub.Api.Repositories;

public class UserRepository(IMongoClient c, IOptions<MongoDbSettings> s)
    : MongoRepository<User>(c, s, "users"), IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email) =>
        await Collection.Find(x => x.Email == email.ToLower()).FirstOrDefaultAsync();

    public async Task<User?> GetByRefreshTokenAsync(string token) =>
        await Collection.Find(x => x.RefreshToken == token).FirstOrDefaultAsync();
}
