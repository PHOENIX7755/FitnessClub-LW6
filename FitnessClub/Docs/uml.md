# UML (PlantUML) — Варіант 9, Fitness Club

## Component Diagram
```plantuml
@startuml
skinparam componentStyle uml2
actor Client

package "Presentation (Controllers)" {
  [AuthController]
  [TrainersController]
  [MembershipsController]
  [SessionsController]
}
package "Business (Services)" {
  interface IAuthService
  interface ITrainerService
  interface IMembershipService
  interface ITrainingService
  interface ITokenService
  [AuthService]
  [TrainerService]
  [MembershipService]
  [TrainingService]
  [TokenService]
}
package "Data Access (Repositories)" {
  interface IUserRepository
  interface ITrainerRepository
  interface IMembershipRepository
  interface ITrainingSessionRepository
  [UserRepository]
  [TrainerRepository]
  [MembershipRepository]
  [TrainingSessionRepository]
}
[MongoDB.Driver] as Driver
database "MongoDB" as Mongo

Client --> [AuthController] : HTTP/JSON + JWT
Client --> [TrainersController]
Client --> [MembershipsController]
Client --> [SessionsController]

[AuthController] ..> IAuthService : requires
[TrainersController] ..> ITrainerService : requires
[MembershipsController] ..> IMembershipService : requires
[SessionsController] ..> ITrainingService : requires

[AuthService] -up- IAuthService : provides
[TrainerService] -up- ITrainerService
[MembershipService] -up- IMembershipService
[TrainingService] -up- ITrainingService
[TokenService] -up- ITokenService

[AuthService] ..> IUserRepository
[AuthService] ..> ITokenService
[TrainerService] ..> ITrainerRepository
[MembershipService] ..> IMembershipRepository
[TrainingService] ..> ITrainingSessionRepository
[TrainingService] ..> ITrainerRepository
[TrainingService] ..> IMembershipRepository

[UserRepository] -up- IUserRepository
[TrainerRepository] -up- ITrainerRepository
[MembershipRepository] -up- IMembershipRepository
[TrainingSessionRepository] -up- ITrainingSessionRepository

[UserRepository] ..> Driver
[TrainerRepository] ..> Driver
[MembershipRepository] ..> Driver
[TrainingSessionRepository] ..> Driver
Driver --> Mongo
@enduml
```

## Sequence Diagram — Задача 1: запис на тренування
```plantuml
@startuml
actor Client
participant SessionsController as C
participant ITrainingService as S
participant IMembershipRepository as MR
participant ITrainerRepository as TR
participant ITrainingSessionRepository as SR
database MongoDB as DB

Client -> C : POST /api/sessions/book (BookSessionRequestDto + JWT)
C -> S : BookSessionAsync(dto)
S -> MR : GetByIdAsync(membershipId)
MR -> DB : find client_memberships
DB --> MR : ClientMembership
MR --> S : membership
S -> TR : GetByIdAsync(trainerId)
TR -> DB : find trainers
DB --> TR : Trainer
TR --> S : trainer
S -> S : перевірки (активний, не прострочений, RemainingVisits>=1, тренер активний)
S -> SR : HasOverlapAsync(trainerId, start, end)
SR -> DB : find training_sessions (Booked, overlap)
DB --> SR : false
SR --> S : false
S -> SR : CreateAsync(session: Booked)
SR -> DB : insertOne
S -> MR : UpdateAsync(membership: RemainingVisits-1)
MR -> DB : replaceOne
S --> C : SessionResponseDto (AutoMapper)
C --> Client : 201 Created
alt порушено правило
  S --> C : NotFound / Conflict / BadRequest exception
  C --> Client : 404 / 409 / 400 (ExceptionMiddleware)
end
@enduml
```
