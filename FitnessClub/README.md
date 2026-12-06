# Fitness Club API (LW4, варіант 9)
1. `docker run -d -p 27017:27017 mongo` (або Atlas -> змініть MongoDb:ConnectionString)
2. `dotnet restore && dotnet run`
3. Swagger: /swagger. Адмін створюється автоматично (AdminSeed в appsettings.json).
4. Flow: register -> login -> Authorize у Swagger -> (Admin) створити Trainer і Membership -> POST /api/sessions/book.
