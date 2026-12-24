**Document version:** 1.0  
**Status:** Initial architecture baseline  
**Project type:** Single-player hotel management / tycoon simulation  
**Primary platform:** Windows PC (Steam target)  
**Game engine:** Unity  
**Programming language:** C#  
**Hotel data provider:** Apaleo  
**Architecture style:** Modular monolith, domain-driven design, provider abstraction
**Game name:** Hotelium

---

# 1. Executive Summary

## 1.1 Product Vision

Build a hotel management tycoon simulation game inspired by games such as Mad Games Tycoon 2, where players manage, operate and expand hotels using real-world hotel property information.

Unlike traditional hotel management games, this project will integrate with Apaleo to retrieve real hotel information, including property details, room types, physical room inventory and other relevant operational data.

The game will transform real hotel information into a fictional, playable business simulation.

Players will be able to:

- Select real hotels and use their actual property information as the starting point.
- Manage hotel operations and business performance.
- Generate fictional guests based on location, seasonality and real-world events.
- Manage reservations, room availability and occupancy.
- Hire and manage employees.
- Control pricing, expenses, revenue and profitability.
- Expand and improve hotel facilities.
- Experience dynamic market conditions and unexpected events.
- Use AI-generated interactions, guest feedback and business scenarios.

The game will not perform actual hotel transactions. All guests, payments and gameplay reservations will be simulated locally.

## 1.2 Core Product Concept

The project combines three major systems:

1. **Real-world hotel data:** Apaleo provides the real hotel/property foundation.
2. **Hotel management simulation:** A custom game engine simulates hotel operations, customers, employees and finances.
3. **Tycoon gameplay:** Players make business decisions, improve their hotels and compete in a dynamic market.

The central principle is:

> Real hotels, fictional business operations, deterministic simulation.

---

# 2. Product Scope

## 2.1 Target Experience

The player starts by selecting an existing hotel property.

The game retrieves its real-world information and creates an initial hotel configuration.

The player then takes responsibility for managing the property.

The hotel operates in a simulated environment where fictional guests make reservations, employees perform their jobs, expenses accumulate and revenue is generated.

The player must balance profitability, customer satisfaction, operational efficiency and long-term growth.

## 2.2 Core Gameplay Loop

1. Select a hotel.
2. Analyze its location, room inventory and facilities.
3. Configure the hotel.
4. Set room prices.
5. Hire employees.
6. Generate market demand.
7. Receive fictional reservations.
8. Welcome and accommodate guests.
9. Manage daily operations.
10. Evaluate financial performance.
11. Improve the hotel.
12. Expand and repeat.

## 2.3 Initial Scope

### In scope

- Real property discovery through Apaleo.
- Property information retrieval.
- Room type and physical room inventory.
- Local guest generation.
- Local reservations.
- Simulated payments and accounting.
- Hotel operations.
- Employee management.
- Hotel financial simulation.
- Event-driven demand.
- Save/load functionality.
- Basic AI-generated content.

### Out of scope for the initial release

- Multiplayer.
- Actual guest bookings.
- Actual payment processing.
- Real customer personal information.
- Real hotel operational modifications.
- Real-world employee management.
- Full PMS replacement.
- Complex online economies.
- Fully autonomous LLM-controlled employees.

---

# 3. Technology Stack

| Component | Technology | Purpose |
|---|---|---|
| Game engine | Unity | Game rendering and interaction |
| Programming language | C# | Game and simulation logic |
| Rendering | Unity 3D | Hotel environment |
| UI | Unity UI Toolkit / uGUI | Game interfaces |
| API integration | Generated C# HTTP client | Apaleo communication |
| API specification | OpenAPI | Contract management |
| Local persistence | SQLite | Game saves and state |
| Configuration | JSON | Game balancing and definitions |
| AI integration | LLM API | Dialogue and dynamic content |
| Testing | NUnit | Domain and simulation tests |
| Version control | Git | Source management |
| CI/CD | GitHub Actions | Build and test automation |

## 3.1 Architectural Principles

- Prefer composition over inheritance.
- Keep business logic independent of Unity presentation.
- Separate game-domain models from external API DTOs.
- Use dependency injection where useful.
- Use deterministic simulation wherever possible.
- Keep AI integrations optional.
- Keep the game playable offline after initial property data acquisition.
- Avoid unnecessary distributed infrastructure.
- Use explicit module boundaries.

---

# 4. System Architecture

## 4.1 High-Level Architecture

The system consists of five primary layers.

### Presentation Layer

Responsible for the visual game experience.

Components:

- Hotel environment.
- Camera and navigation.
- Building and furniture placement.
- Employee and guest visualization.
- Management dashboards.
- Menus and interaction controls.
- Animations and visual feedback.

Unity-specific components must not contain business rules.

### Application Layer

Coordinates gameplay operations.

Responsibilities:

- Commands.
- Queries.
- Use cases.
- Application services.
- Event handlers.
- Transaction coordination.

Examples:

- Select hotel.
- Create reservation.
- Assign employee.
- Change room pricing.
- Purchase furniture.
- Advance simulation.

### Domain Layer

Contains the actual game rules.

Modules:

- Property Management.
- Hotel Construction.
- Room Management.
- Guest Management.
- Reservation Management.
- Employee Management.
- Financial Management.
- Market Simulation.
- Event Management.
- Reputation and Progression.

This layer must not depend on Unity, HTTP clients or Apaleo-specific classes.

### Infrastructure Layer

Provides external integrations and technical implementations.

Components:

- Apaleo adapter.
- Local hotel provider.
- SQLite persistence.
- AI provider.
- OpenAPI-generated clients.
- Configuration loading.

### Simulation Layer

Responsible for progressing the game world.

Components:

- Simulation clock.
- Event scheduler.
- Guest demand generator.
- Guest lifecycle.
- Employee scheduling.
- Room operations.
- Financial calculations.
- Market conditions.

---

# 5. Apaleo Integration Architecture

## 5.1 Integration Strategy

Apaleo will serve as the real-world hotel data provider.

The game will retrieve relevant information from Apaleo and transform it into its internal hotel domain.

The game will not directly expose Apaleo models to its domain logic.

The architecture must support two implementations:

1. Apaleo-backed provider.
2. Local PMS-compatible provider.

Both providers implement the same internal interfaces.

This allows the game to replace Apaleo without changing its core business logic.

## 5.2 Provider Architecture

```text
                    HOTEL GAME
                        |
                        v
                Application Layer
                        |
                        v
                IHotelProvider
                        |
             +----------+----------+
             |                     |
             v                     v
       Apaleo Adapter        Local PMS Adapter
             |                     |
             v                     v
       Apaleo API             Local Database
             |                     |
             +----------+----------+
                        |
                        v
                 Game Domain Models
```

## 5.3 Internal Interfaces

Initial illustrative interfaces:

```csharp
public interface IHotelProvider
{
    Task<IReadOnlyList<Property>> GetPropertiesAsync();

    Task<Property?> GetPropertyAsync(string propertyId);

    Task<IReadOnlyList<Room>> GetRoomsAsync(
        string propertyId);

    Task<IReadOnlyList<RoomType>> GetRoomTypesAsync(
        string propertyId);

    Task<IReadOnlyList<Reservation>> GetReservationsAsync(
        string propertyId);

    Task<Reservation> CreateReservationAsync(
        CreateReservationRequest request);

    Task CancelReservationAsync(string reservationId);
}
```

The final interfaces must be determined after reviewing the actual Apaleo Swagger and identifying required capabilities.

## 5.4 Provider Implementations

### ApaleoHotelProvider

Responsibilities:

- Authentication.
- API communication.
- Property retrieval.
- Room inventory retrieval.
- Room type retrieval.
- Relevant availability information.
- Mapping external models to game models.
- Error handling and retry policies.
- API rate-limit handling.

### LocalHotelProvider

Responsibilities:

- Local property information.
- Local room inventory.
- Local reservation operations.
- Local availability calculations.
- Local persistence.
- Compatible request/response behavior for supported operations.

## 5.5 API Contract Strategy

Maintain three distinct contracts.

**Contract A — Apaleo External Contract**

The actual Apaleo OpenAPI specification and generated API client.

**Contract B — Internal Game Contract**

The application's own interfaces, entities and domain models.

**Contract C — Local PMS Compatibility Contract**

An OpenAPI specification implementing the subset of Apaleo capabilities required by the game.

Important: compatibility applies only to explicitly supported operations. It does not imply full Apaleo API compatibility.

## 5.6 API Discovery Work

The existing Swagger specification is approximately 50,586 lines and 1.5 MB.

Before implementation, perform automated analysis.

Extract:

- All API paths.
- HTTP methods.
- Operation IDs.
- Request schemas.
- Response schemas.
- Referenced components.
- Authentication requirements.
- Pagination.
- Error responses.
- Rate-limit information.
- Required and optional properties.

Create a capability catalog.

Suggested output:

```text
OpenAPI Analysis
    |
    +-- Properties
    |
    +-- Room Types
    |
    +-- Physical Rooms
    |
    +-- Reservations
    |
    +-- Availability
    |
    +-- Rates and Pricing
    |
    +-- Guest Information
    |
    +-- Housekeeping
    |
    +-- Payments
    |
    +-- Other Capabilities
```

Each operation should be classified as:

- Required.
- Useful.
- Not required.
- Requires further investigation.

Do not implement every available endpoint.

## 5.7 Initial API Capability Matrix

| Capability | Initial strategy |
|---|---|
| Property discovery | Apaleo |
| Property details | Apaleo |
| Room types | Apaleo |
| Physical rooms | Apaleo, subject to API availability |
| Property facilities | Apaleo where available |
| Existing reservations | Optional, read-only and authorized |
| Game reservations | Local implementation |
| Availability | Local game state |
| Payments | Local implementation |
| Invoices | Local implementation |
| Guest generation | Local implementation |
| Employees | Local implementation |
| Housekeeping | Local implementation |
| Construction | Local implementation |
| Financial reporting | Local implementation |

All external API capabilities and mappings require validation against the actual Swagger.

---

# 6. Property and Hotel Domain

## 6.1 Property

Represents the selected real-world hotel.

Initial attributes:

- Property ID.
- External provider ID.
- Name.
- Address.
- Country.
- City.
- Coordinates.
- Time zone.
- Currency.
- Property description.
- Facilities.
- Room inventory.
- Property configuration.

The game must preserve the relationship between external property identifiers and internal game identifiers.

## 6.2 Room Types

Represents categories of rooms available in a hotel.

Examples:

- Standard Single.
- Standard Double.
- Deluxe.
- Suite.
- Family Room.
- Presidential Suite.

Attributes:

- Room type ID.
- Name.
- Description.
- Maximum occupancy.
- Bed configuration.
- Amenities.
- Base quality.
- Base pricing configuration.

## 6.3 Physical Rooms

Represents individual rooms within the property.

Attributes:

- Room ID.
- External room ID.
- Room number or identifier.
- Room type.
- Floor.
- Capacity.
- Current operational status.
- Cleanliness.
- Maintenance condition.
- Quality score.

The exact mapping between Apaleo room types, units and game rooms must be validated during API discovery.

## 6.4 Real Data and Game Extensions

Real property information is the baseline.

The game can add fictional or simulated attributes.

For example:

```text
Real property:
    Name: Example Hotel
    Location: Munich
    Room types: Standard, Deluxe, Suite
    Physical rooms: Imported inventory

Game extension:
    Hotel reputation: 65
    Cleanliness: 85
    Service quality: 70
    Guest satisfaction: 78
    Operational efficiency: 72
```

Game-specific attributes must never be written back to Apaleo.

---

# 7. Guest Generation System

## 7.1 Overview

All guests are fictional and generated locally.

Guest generation is driven by:

- Property location.
- Local market characteristics.
- Events.
- Seasonality.
- Day of the week.
- Weather.
- Hotel reputation.
- Room availability.
- Room pricing.
- Competitor pricing.

The system must produce varied guest profiles and realistic demand fluctuations.

## 7.2 Guest Segments

Initial segments:

| Segment | Characteristics |
|---|---|
| Business Traveler | Weekday stays, short duration, connectivity |
| Tourist | Sightseeing, weekend demand |
| Family | Multiple occupants, longer stays |
| Event Visitor | Event-driven travel |
| Luxury Traveler | Higher budget, service expectations |
| Budget Traveler | Price-sensitive |
| Long-stay Guest | Extended stays and additional requirements |

## 7.3 Guest Profile

```csharp
public class GuestProfile
{
    public Guid Id { get; set; }

    public GuestSegment Segment { get; set; }

    public decimal Budget { get; set; }

    public int PartySize { get; set; }

    public int StayDuration { get; set; }

    public float PriceSensitivity { get; set; }

    public float ServiceExpectation { get; set; }

    public List<string> Preferences { get; set; }
}
```

## 7.4 Demand Generation

Initial proposed demand model:

```text
Market Demand =
    Location Attractiveness
    + Event Impact
    + Seasonality
    + Hotel Reputation
    + Pricing Competitiveness
    + Weather Impact
    + Day-of-Week Effect
```

Weights and formulas must be calibrated through gameplay testing.

Guest arrival volume should use a stochastic model, such as a Poisson distribution, rather than fixed daily guest counts.

## 7.5 Guest Lifecycle

```text
Potential Guest
      |
      v
Travel Interest
      |
      v
Booking Decision
      |
      v
Reservation Created
      |
      v
Arrival
      |
      v
Check-in
      |
      v
Hotel Stay
      |
      v
Check-out
      |
      v
Review and Satisfaction
```

Guest lifecycle transitions must be deterministic given the same simulation state and random seed.

---

# 8. Market and Event Simulation

## 8.1 Event System

Events are first-class domain entities.

Examples:

- Festivals.
- Trade fairs.
- Conferences.
- Concerts.
- Sports events.
- Public holidays.
- Christmas markets.
- Weather disruptions.

## 8.2 Market Event Model

```csharp
public class MarketEvent
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string LocationId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public float DemandMultiplier { get; set; }

    public List<GuestSegment> AffectedSegments { get; set; }
}
```

## 8.3 Event Effects

An event can influence:

- Booking demand.
- Guest segment distribution.
- Room prices.
- Occupancy.
- Competitor activity.
- Guest expectations.

Events should not directly create reservations. They influence the market demand system, which determines booking probabilities.

---

# 9. Reservation Management

Reservations in the game are fictional and locally managed.

## 9.1 Reservation Model

```csharp
public class GameReservation
{
    public Guid Id { get; set; }

    public Guid GuestId { get; set; }

    public Guid RoomId { get; set; }

    public DateTime CheckIn { get; set; }

    public DateTime CheckOut { get; set; }

    public decimal TotalPrice { get; set; }

    public ReservationStatus Status { get; set; }
}
```

## 9.2 Reservation Operations

- Create reservation.
- Cancel reservation.
- Modify dates.
- Assign room.
- Check availability.
- Check in.
- Check out.
- Calculate revenue.

## 9.3 Important Rule

Game reservations must never be created through the real Apaleo reservation-writing endpoints.

The local implementation owns game reservations.

The Apaleo adapter may retrieve authorized baseline data, but all fictional booking activity remains local.

---

# 10. Financial and Payment Simulation

## 10.1 Financial System

All financial transactions are simulated.

No real payment gateway is required.

The game needs an internal accounting ledger.

## 10.2 Revenue Sources

- Room reservations.
- Restaurant services.
- Room service.
- Spa.
- Parking.
- Additional hotel services.
- Events and conferences.

## 10.3 Expenses

- Employee salaries.
- Utilities.
- Cleaning supplies.
- Maintenance.
- Food and beverages.
- Marketing.
- Furniture and equipment.
- Construction.
- Taxes and operational fees.

## 10.4 Ledger Model

```csharp
public class FinancialTransaction
{
    public Guid Id { get; set; }

    public DateTime Timestamp { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; }

    public Guid? ReservationId { get; set; }
}
```

The ledger should be append-only for financial events. Corrections should use compensating entries rather than silently modifying historical transactions.

---

# 11. Employee Management

Employees are simulated game entities.

Initial employee roles:

- Receptionist.
- Housekeeper.
- Maintenance Technician.
- Hotel Manager.
- Restaurant Staff.
- Security.
- Accountant.

Each employee should have:

- Skills.
- Experience.
- Salary.
- Productivity.
- Fatigue.
- Morale.
- Work schedule.
- Assigned department.

Employee productivity should influence operational quality.

For example, insufficient housekeeping capacity can increase room-cleaning delays and reduce room availability.

Employee behaviour should use deterministic utility-based AI initially, rather than requiring an LLM.

---

# 12. Simulation Engine

## 12.1 Simulation Clock

The game requires an independent simulation clock.

Real-world time and game time must be separate.

The player can accelerate or pause simulation.

Initial speed settings:

- 1x.
- 10x.
- 60x.
- 240x.

These are proposed gameplay settings and can be changed during balancing.

## 12.2 Simulation Systems

Each system implements a common lifecycle:

```csharp
public interface IGameSystem
{
    void Initialize(GameContext context);

    void Tick(SimulationContext context);
}
```

Initial systems:

- Guest Demand System.
- Reservation System.
- Guest Lifecycle System.
- Employee Scheduling System.
- Housekeeping System.
- Room Availability System.
- Financial System.
- Market Event System.
- Reputation System.

## 12.3 Event-Driven Operations

Example:

```text
GuestCheckedOut
       |
       v
RoomNeedsCleaning
       |
       v
CleaningTaskCreated
       |
       v
EmployeeAssigned
       |
       v
CleaningCompleted
       |
       v
RoomReady
       |
       v
RoomAvailable
```

Systems should communicate through domain events where appropriate.

## 12.4 Determinism

The simulation should support:

- Seeded random generation.
- Reproducible simulation results.
- Consistent save/load behaviour.
- Debugging and event replay where practical.

AI-generated content should not affect financial calculations unless explicitly converted into validated game-domain commands.

---

# 13. AI Integration

AI is an optional content and interaction layer.

It must not become the source of truth for game state.

## 13.1 AI Features

| Feature | Implementation |
|---|---|
| Guest dialogue | LLM |
| Guest complaints | LLM |
| Guest reviews | LLM |
| Employee dialogue | LLM |
| Dynamic scenarios | LLM-assisted |
| Guest generation | Algorithm |
| Guest movement | Game AI |
| Employee productivity | Deterministic simulation |
| Financial calculations | Deterministic simulation |
| Market demand | Deterministic simulation |

## 13.2 AI Architecture

```text
Game State
    |
    v
Context Builder
    |
    v
AI Provider
    |
    v
Structured Output
    |
    v
Validation
    |
    v
Presentation / Approved Game Command
```

AI output must be validated before it can affect the game.

The game should continue functioning when the AI provider is unavailable.

---

# 14. Persistence and Save Games

## 14.1 Database

Use SQLite for local persistence.

## 14.2 Save-Game Components

```text
SaveGame
 |
 +-- GameMetadata
 |
 +-- PropertyState
 |
 +-- BuildingState
 |
 +-- RoomState
 |
 +-- FurnitureState
 |
 +-- GuestState
 |
 +-- ReservationState
 |
 +-- EmployeeState
 |
 +-- FinancialState
 |
 +-- MarketState
 |
 +-- SimulationState
      |
      +-- CurrentGameTime
      +-- RandomSeed
      +-- PendingEvents
```

## 14.3 Persistence Requirements

- Manual saving.
- Automatic saving.
- Multiple save slots.
- Versioned save schemas.
- Database migrations.
- Recovery from interrupted saves.
- Consistent snapshots of simulation state.

Unity GameObjects must not be used as the persistence model. Save domain data and reconstruct presentation objects when loading.

---

# 15. Suggested Repository Structure

```text
HotelTycoon/
|
+-- Assets/
|   |
|   +-- Game/
|       |
|       +-- Presentation/
|       |   +-- Buildings/
|       |   +-- Characters/
|       |   +-- Furniture/
|       |   +-- UI/
|       |   +-- Camera/
|       |
|       +-- Application/
|       |   +-- Commands/
|       |   +-- Queries/
|       |   +-- EventHandlers/
|       |
|       +-- Domain/
|       |   +-- Property/
|       |   +-- Construction/
|       |   +-- Rooms/
|       |   +-- Guests/
|       |   +-- Reservations/
|       |   +-- Employees/
|       |   +-- Economy/
|       |   +-- Simulation/
|       |
|       +-- Infrastructure/
|       |   +-- PMS/
|       |   |   +-- Apaleo/
|       |   |   +-- Local/
|       |   |
|       |   +-- Persistence/
|       |   +-- AI/
|       |
|       +-- Configuration/
|
+-- Contracts/
|   +-- Apaleo/
|   +-- LocalPMS/
|   +-- GameExtensions/
|
+-- Tests/
|   +-- DomainTests/
|   +-- SimulationTests/
|   +-- IntegrationTests/
|
+-- Documentation/
    +-- Architecture/
    +-- API/
    +-- Domain/
    +-- Development/
```

Use Unity Assembly Definitions to enforce dependency boundaries.

---

# 16. Development Lifecycle and Roadmap

Development should proceed through incremental, testable milestones.

## Phase 0 — Discovery and Architecture

**Objective:** Understand the external API and finalize the internal domain model.

Tasks:

- [ ] Obtain and version the Swagger specification.
- [ ] Parse the complete OpenAPI document.
- [ ] Extract endpoint and schema catalogs.
- [ ] Identify property-related endpoints.
- [ ] Identify room and room-type endpoints.
- [ ] Identify reservation-related endpoints.
- [ ] Identify availability-related endpoints.
- [ ] Review authentication requirements.
- [ ] Review API rate limits and pagination.
- [ ] Create API capability catalog.
- [ ] Create reuse-versus-replicate matrix.
- [ ] Define internal domain models.
- [ ] Define provider interfaces.
- [ ] Define local compatibility contract.
- [ ] Create initial architecture decision records.

**Deliverables:**

- API Capability Map.
- Domain Model.
- API Integration Specification.
- Architecture Decision Records.

**Exit criteria:** Every initial game capability has an identified data source and implementation strategy.

## Phase 1 — Core Simulation

**Objective:** Build a playable hotel simulation without requiring 3D graphics.

Tasks:

- [ ] Implement game clock.
- [ ] Implement event scheduler.
- [ ] Implement hotel and property models.
- [ ] Implement room and room-type models.
- [ ] Implement guest profiles.
- [ ] Implement guest generation.
- [ ] Implement reservation lifecycle.
- [ ] Implement room availability.
- [ ] Implement basic revenue calculations.
- [ ] Implement expense calculations.
- [ ] Implement SQLite persistence.
- [ ] Implement deterministic simulation tests.

**Deliverable:** A console-driven or test-driven hotel simulation capable of operating a small hotel.

**Exit criteria:** Guests can be generated, reservations created, rooms occupied, guests checked out and finances calculated correctly.

## Phase 2 — Apaleo Integration

**Objective:** Connect the game to real hotel data.

Tasks:

- [ ] Implement Apaleo authentication.
- [ ] Implement property discovery.
- [ ] Implement property selection.
- [ ] Implement property details retrieval.
- [ ] Implement room-type retrieval.
- [ ] Implement physical room retrieval where supported.
- [ ] Implement external-to-internal model mapping.
- [ ] Implement error handling.
- [ ] Implement API caching.
- [ ] Implement local property snapshots.
- [ ] Test against authorized Apaleo test data.

**Deliverable:** The player can select a real property and initialize a local game from its data.

**Exit criteria:** Property information can be imported without creating or modifying real hotel transactions.

## Phase 3 — Hotel Construction and Presentation

**Objective:** Build the visual hotel experience.

Tasks:

- [ ] Set up Unity project.
- [ ] Integrate modular asset packs.
- [ ] Implement camera controls.
- [ ] Implement floor and wall construction.
- [ ] Implement grid-based placement.
- [ ] Implement furniture placement.
- [ ] Implement room recognition.
- [ ] Implement visual room status.
- [ ] Implement hotel management UI.

**Deliverable:** Players can visually interact with their hotel and modify supported game-specific layouts and furniture.

**Exit criteria:** The hotel environment can be constructed, loaded and rendered from persisted game state.

## Phase 4 — Hotel Operations

**Objective:** Introduce employees and autonomous hotel operations.

Tasks:

- [ ] Implement employee entities.
- [ ] Implement hiring and firing.
- [ ] Implement employee skills.
- [ ] Implement employee scheduling.
- [ ] Implement task assignment.
- [ ] Implement housekeeping.
- [ ] Implement maintenance.
- [ ] Implement check-in and check-out workflows.
- [ ] Implement guest satisfaction.
- [ ] Implement operational efficiency calculations.

**Deliverable:** The hotel operates with employees and simulated guests.

## Phase 5 — Business and Market Simulation

**Objective:** Introduce long-term tycoon gameplay.

Tasks:

- [ ] Implement dynamic pricing.
- [ ] Implement hotel reputation.
- [ ] Implement location-based demand.
- [ ] Implement seasonality.
- [ ] Implement event-based demand.
- [ ] Implement weather effects.
- [ ] Implement competitor simulation.
- [ ] Implement marketing.
- [ ] Implement business progression.
- [ ] Implement hotel expansion.

**Deliverable:** Players can develop and grow a hotel business.

## Phase 6 — AI and Game Polish

**Objective:** Add richer interactions and improve the player experience.

Tasks:

- [ ] Implement AI guest dialogue.
- [ ] Implement AI-generated reviews.
- [ ] Implement dynamic incidents.
- [ ] Implement employee dialogue.
- [ ] Add sound and animations.
- [ ] Improve tutorials.
- [ ] Balance game difficulty.
- [ ] Optimize performance.
- [ ] Prepare initial Steam build.

**Deliverable:** A polished playable release candidate.

---

# 17. Testing Strategy

## 17.1 Domain Tests

Test:

- Reservation creation.
- Room availability.
- Check-in/check-out.
- Room assignment.
- Financial calculations.
- Guest satisfaction.
- Employee productivity.
- Market demand.

## 17.2 Integration Tests

Test:

- Apaleo authentication.
- Property retrieval.
- Room inventory mapping.
- API error handling.
- Pagination.
- Rate limits.
- Local provider compatibility.

## 17.3 Simulation Tests

Test:

- Simulation determinism.
- Guest generation distribution.
- Event impact.
- Employee scheduling.
- Occupancy calculations.
- Financial consistency.
- Save/load consistency.

## 17.4 End-to-End Tests

Example scenario:

1. Import a property.
2. Initialize the game.
3. Generate guests.
4. Create reservations.
5. Assign rooms.
6. Simulate check-in.
7. Simulate hotel stays.
8. Complete check-out.
9. Calculate revenue.
10. Save the game.
11. Reload the game.
12. Verify state consistency.

---

# 18. Non-Functional Requirements

## Performance

- Simulation must remain responsive with increasing guest counts.
- Rendering must be independent of simulation frequency.
- Background operations must not block the main Unity thread.
- API calls must be asynchronous.
- AI calls must never block the simulation loop.

## Reliability

- The game must work offline after property initialization.
- External API failures must not corrupt save games.
- Simulation state must survive application restarts.
- Save operations must be recoverable.

## Security

- Apaleo credentials must not be committed to source control.
- API credentials must be stored securely.
- No real guest personal information should be imported into game saves.
- No actual payment information should be collected.
- LLM API credentials must be protected.

## Maintainability

- External API models must be isolated.
- Domain modules must be independently testable.
- Game configurations should be data-driven.
- Save schemas must be versioned.
- Simulation rules should be configurable.

---

# 19. Architectural Decisions

| ID | Decision | Status |
|---|---|---|
| ADR-001 | Use Unity as game engine | Accepted |
| ADR-002 | Use C# as primary language | Accepted |
| ADR-003 | Use modular monolith architecture | Accepted |
| ADR-004 | Use Apaleo as initial real-world hotel provider | Accepted |
| ADR-005 | Use a provider abstraction | Accepted |
| ADR-006 | Implement a compatible subset of Apaleo API locally | Accepted |
| ADR-007 | Keep fictional reservations local | Accepted |
| ADR-008 | Implement payments locally | Accepted |
| ADR-009 | Generate guests algorithmically | Accepted |
| ADR-010 | Use SQLite for local persistence | Proposed |
| ADR-011 | Use deterministic simulation | Accepted |
| ADR-012 | Use LLMs for content and interactions, not authoritative game logic | Accepted |
| ADR-013 | Support offline gameplay after property initialization | Accepted |

---

# 20. Risks and Open Questions

## Apaleo Integration

- Which exact Apaleo endpoints are available in the existing Swagger?
- Which API permissions are required?
- Can the selected account access the intended real properties?
- Which property details and facilities are available?
- Can physical room-level inventory be retrieved?
- Are there restrictions on displaying property information in a commercial game?
- What API usage and caching restrictions apply?

## Hotel Simulation

- Should the game preserve the original room inventory exactly?
- Can players construct additional rooms?
- Can players modify room types?
- Should hotel facilities be editable?
- Should the game support multiple properties per save?

## Gameplay

- Should players start with an existing hotel or purchase one?
- Should the game simulate an existing property's financial history?
- How detailed should employee movement and task management be?
- Should restaurant and additional services be included in the initial release?
- How should competitors and hotel market share work?

## Technical

- Which Unity rendering pipeline should be used?
- Which 3D asset style should be selected?
- Should the local PMS expose an HTTP API or initially implement the provider interface directly?
- Should AI content be generated online only or support configurable local models?

---

# 21. Definition of MVP

The first MVP should demonstrate the project's core differentiator.

A successful MVP must allow a player to:

1. Launch the game.
2. Connect to Apaleo.
3. Browse available properties.
4. Select a real hotel.
5. Import its available property and room information.
6. Start a new game using that property.
7. Generate fictional guests based on its location.
8. Generate local reservations.
9. Assign rooms.
10. Simulate guest arrivals and departures.
11. Calculate simulated payments and hotel revenue.
12. Save and reload the game.

The MVP does not require sophisticated 3D construction, advanced AI, multiplayer or a full hotel management suite.

**The first milestone is proving that real hotel data can power a completely fictional but functional hotel business simulation.**

---

# 22. Immediate Next Steps

The first development sprint should focus on discovery, not visual implementation.

Priority order:

1. Obtain the existing Swagger file.
2. Parse and index the specification.
3. Produce an endpoint inventory.
4. Identify all relevant property, room, reservation and availability operations.
5. Inspect actual request and response schemas.
6. Build the Apaleo capability matrix.
7. Define the internal game-domain models.
8. Finalize provider interfaces.
9. Create the initial Unity and C# project structure.
10. Implement a small vertical slice using a local hotel provider before connecting Apaleo.

## Final Architectural Principle

The game must own its simulation, its fictional guests, its financial system and its progression.

Apaleo supplies real-world hotel information.

The local PMS provides a compatible alternative for hotel-management operations.

The game domain sits above both and remains independent.

This separation is the foundation that will allow the project to grow without becoming dependent on a single external hotel-management platform.

---

**Document status:** Ready for technical discovery and architecture implementation.

**Next artifact to produce:** Apaleo Swagger Analysis & API-to-Game Capability Mapping.