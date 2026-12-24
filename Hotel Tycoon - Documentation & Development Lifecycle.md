
**Document type:** Project documentation strategy\
**Status:** Proposed\
**Version:** 1.0\
**Purpose:** Define the documentation structure, responsibilities,
dependencies, and development lifecycle for Hotel Tycoon.

------------------------------------------------------------------------

## 1. Objective

This document establishes a maintainable documentation system for Hotel
Tycoon. The goal is to keep product vision, gameplay design, external
API discovery, software architecture, implementation standards,
planning, and quality requirements clearly separated.

The documentation should be actionable: each document must have a
defined purpose, expected contents, dependencies, and tangible
deliverables. It should support both human developers and AI coding
agents without duplicating decisions across multiple files.

The project should follow this lifecycle:

**Discovery → Requirements → Architecture → Game-system design →
Implementation → Testing → Release**

The existing **Hotel Tycoon --- Project Foundation & Technical
Architecture** remains the initial architecture baseline. This structure
expands that document into a complete documentation system rather than
replacing it.

------------------------------------------------------------------------

## 2. Recommended documentation structure

``` text
Documentation/
│
├── 00-project-management/
│   ├── 00-documentation-index.md
│   ├── 01-project-charter.md
│   ├── 02-product-vision.md
│   ├── 03-game-design-document.md
│   ├── 04-scope-and-requirements.md
│   └── 05-glossary.md
│
├── 01-discovery/
│   ├── 01-apaleo-api-analysis.md
│   ├── 02-api-capability-matrix.md
│   ├── 03-data-source-analysis.md
│   ├── 04-technical-feasibility.md
│   └── 05-risk-assessment.md
│
├── 02-architecture/
│   ├── 01-system-architecture.md
│   ├── 02-domain-model.md
│   ├── 03-application-architecture.md
│   ├── 04-integration-architecture.md
│   ├── 05-data-architecture.md
│   ├── 06-simulation-architecture.md
│   └── 07-technical-decisions/
│       ├── ADR-001-engine-selection.md
│       ├── ADR-002-provider-abstraction.md
│       ├── ADR-003-local-persistence.md
│       └── ADR-004-simulation-engine.md
│
├── 03-game-systems/
│   ├── 01-property-management.md
│   ├── 02-construction-and-building.md
│   ├── 03-room-management.md
│   ├── 04-guest-generation.md
│   ├── 05-reservation-management.md
│   ├── 06-employee-management.md
│   ├── 07-hotel-operations.md
│   ├── 08-economy-and-finance.md
│   ├── 09-market-and-demand.md
│   ├── 10-events-and-seasonality.md
│   ├── 11-reputation-and-satisfaction.md
│   └── 12-ai-and-dialogue.md
│
├── 04-implementation/
│   ├── 01-development-standards.md
│   ├── 02-project-structure.md
│   ├── 03-coding-guidelines.md
│   ├── 04-testing-strategy.md
│   ├── 05-save-game-and-migrations.md
│   └── 06-build-and-deployment.md
│
├── 05-planning/
│   ├── 01-development-roadmap.md
│   ├── 02-epics-and-features.md
│   ├── 03-user-stories.md
│   ├── 04-task-breakdown.md
│   └── 05-milestones-and-release-plan.md
│
└── 06-quality-and-release/
    ├── 01-quality-requirements.md
    ├── 02-performance-requirements.md
    ├── 03-acceptance-criteria.md
    ├── 04-release-checklist.md
    └── 05-known-issues.md
```

This structure separates six concerns:

1.  **Project management:** what the project is and how its
    documentation is organized.
2.  **Discovery:** what external systems and technical constraints
    actually allow.
3.  **Architecture:** how the software is structured.
4.  **Game systems:** how individual gameplay mechanics work.
5.  **Implementation and planning:** how work is built, tested, and
    tracked.
6.  **Quality and release:** how completion and release readiness are
    verified.

------------------------------------------------------------------------

## 3. Document responsibilities

### 3.1 Project management and product definition

These documents establish what is being built, why it is being built,
and what the player should experience.

  --------------------------------------------------------------------------------
  Document                         Scope                   Expected deliverable
  -------------------------------- ----------------------- -----------------------
  `00-documentation-index.md`      Navigation, document    Documentation entry
                                   status, dependencies,   point
                                   ownership, versioning   

  `01-project-charter.md`          Objectives,             Agreed project charter
                                   constraints,            
                                   assumptions, success    
                                   criteria, project       
                                   boundaries              

  `02-product-vision.md`           Game concept, target    Clear product direction
                                   audience, player        
                                   experience,             
                                   differentiators, design 
                                   principles              

  `03-game-design-document.md`     Core gameplay loop,     High-level gameplay
                                   progression, game       specification
                                   modes, player actions,  
                                   mechanics               

  `04-scope-and-requirements.md`   Functional and          Testable requirements
                                   non-functional          
                                   requirements, MVP       
                                   scope, exclusions       

  `05-glossary.md`                 Game, hotel, PMS,       Shared vocabulary
                                   domain, and technical   
                                   terminology             
  --------------------------------------------------------------------------------

The Game Design Document should describe what the player experiences,
not how the underlying code works.

Examples of gameplay-level statements:

-   The player can select a hotel to manage.
-   The player can construct, furnish, and expand hotel spaces.
-   Guests arrive according to market demand and property
    characteristics.
-   The player hires and manages employees.
-   Hotel performance influences reputation and future demand.

Technical implementation details belong in architecture and engineering
documents.

### 3.2 Discovery and external API analysis

This phase is especially important because Apaleo is the initial source
of real property and hotel data.

  -------------------------------------------------------------------------------
  Document                        Scope                   Expected deliverable
  ------------------------------- ----------------------- -----------------------
  `01-apaleo-api-analysis.md`     OpenAPI structure,      Verified API reference
                                  endpoints, schemas,     
                                  authentication,         
                                  pagination, rate        
                                  limits, errors          

  `02-api-capability-matrix.md`   Mapping between Apaleo  API coverage matrix
                                  capabilities and game   
                                  features                

  `03-data-source-analysis.md`    Data ownership,         Data ownership model
                                  availability, external  
                                  dependencies, caching,  
                                  licensing               

  `04-technical-feasibility.md`   Unity compatibility,    Feasibility assessment
                                  SDK generation,         
                                  integration, offline    
                                  operation, constraints  

  `05-risk-assessment.md`         API limitations,        Risk register
                                  external dependencies,  
                                  licensing, data         
                                  quality, implementation 
                                  risks                   
  -------------------------------------------------------------------------------

The Apaleo analysis must be based on the actual Swagger/OpenAPI
specification. Endpoint names, request models, response models,
authentication details, and capabilities must not be invented or
assumed.

The API capability matrix should distinguish external data from local
game behavior.

Example:

  Game capability               Apaleo source           Local implementation   Status
  ----------------------------- ----------------------- ---------------------- ---------
  Property discovery            To be verified          No                     Pending
  Property details              To be verified          Cached snapshot        Pending
  Room types                    To be verified          Local game model       Pending
  Physical rooms                To be verified          Local game model       Pending
  Fictional game reservations   Not used for creation   Yes                    Planned
  Generated guests              Not applicable          Yes                    Planned
  Simulated payments            Not applicable          Yes                    Planned

The intended principle is: **real property information, fictional hotel
operations.**

New game reservations, generated guests, employee operations, payments,
housekeeping, construction, and financial simulation must remain local
to the game. Do not create real bookings or process real payments. Avoid
importing personal guest information into game saves. Confirm Apaleo's
terms, permissions, caching rules, and content licensing before
commercial use.

### 3.3 Architecture and domain design

This phase defines the software structure and the boundaries between
systems.

  ----------------------------------------------------------------------------------
  Document                           Scope                   Expected deliverable
  ---------------------------------- ----------------------- -----------------------
  `01-system-architecture.md`        Modules, dependencies,  System architecture
                                     components,             
                                     architectural overview  

  `02-domain-model.md`               Entities, value         Domain model
                                     objects, aggregates,    
                                     domain services,        
                                     events, invariants      

  `03-application-architecture.md`   Commands, queries,      Application-layer
                                     handlers, use cases,    design
                                     application workflows   

  `04-integration-architecture.md`   Apaleo adapter,         Integration design
                                     provider abstraction,   
                                     local PMS, mapping      

  `05-data-architecture.md`          SQLite schema,          Data architecture
                                     persistence boundaries, 
                                     data ownership,         
                                     migrations              

  `06-simulation-architecture.md`    Game clock, event       Simulation architecture
                                     scheduler,              
                                     deterministic           
                                     simulation, update      
                                     cycles                  
  ----------------------------------------------------------------------------------

These documents should answer questions such as:

-   What is a hotel in the game domain?
-   What is the difference between a physical room and a room type?
-   How does a guest become a reservation?
-   How is room availability calculated?
-   How do reservations interact with housekeeping?
-   How does the simulation advance?
-   Which systems are allowed to modify financial state?
-   How can Apaleo be replaced without rewriting the game?

A critical architectural rule is that the game domain must not depend
directly on Apaleo models or generated API classes.

``` text
             Apaleo API
                 |
                 v
          Apaleo Adapter
                 |
                 v
          Internal Models
                 |
                 v
             Game Domain
                 |
        +--------+--------+
        |                 |
        v                 v
   Game Systems       SQLite
```

The three contracts must remain distinct:

1.  **External Apaleo contract:** the actual OpenAPI specification and
    any generated client.
2.  **Internal game contract:** stable game interfaces, domain entities,
    and internal DTOs.
3.  **Local PMS compatibility contract:** the locally implemented subset
    of capabilities required by the game.

Compatibility does not mean implementing the entire Apaleo API. It means
implementing only the verified subset that the game needs.

### 3.4 Game systems and gameplay mechanics

Each gameplay system should have its own specification. This keeps
mechanics understandable and allows implementation to proceed system by
system.

  -----------------------------------------------------------------------
  System                              Main responsibilities
  ----------------------------------- -----------------------------------
  Property management                 Property selection, hotel
                                      information, facilities, property
                                      configuration

  Construction and building           Floors, walls, rooms, furniture,
                                      placement, expansion

  Room management                     Room types, condition, cleaning
                                      status, occupancy, availability

  Guest generation                    Guest profiles, segments, arrival
                                      patterns, preferences, behavior

  Reservation management              Booking creation, modification,
                                      cancellation, room assignment,
                                      check-in, check-out

  Employee management                 Recruitment, salaries, skills,
                                      schedules, fatigue, morale

  Hotel operations                    Housekeeping, maintenance,
                                      reception, restaurant, other
                                      departments

  Economy and finance                 Revenue, expenses, cash flow,
                                      loans, profitability, financial
                                      reports

  Market and demand                   Pricing, competitors, market
                                      attractiveness, customer demand

  Events and seasonality              Trade fairs, concerts, holidays,
                                      weather, seasonal demand

  Reputation and satisfaction         Guest experience, reviews,
                                      complaints, hotel ratings

  AI and dialogue                     Guest conversations, employee
                                      dialogue, reviews, dynamic
                                      scenarios
  -----------------------------------------------------------------------

Use the same template for every game-system document:

1.  Purpose and responsibilities.
2.  Gameplay rules.
3.  Functional requirements.
4.  Domain entities and relationships.
5.  Business rules and calculations.
6.  Events and interactions with other systems.
7.  User interface requirements.
8.  Edge cases and failure scenarios.
9.  Acceptance criteria.
10. Testing scenarios.

Each document should be detailed enough for a developer or AI coding
agent to implement the system without making major gameplay decisions
independently.

### 3.5 Implementation and engineering standards

This section translates architecture into concrete engineering
practices.

  -----------------------------------------------------------------------
  Document                            Scope
  ----------------------------------- -----------------------------------
  `01-development-standards.md`       Branching, commits, code reviews,
                                      versioning, development workflow

  `02-project-structure.md`           Unity folders, assemblies,
                                      namespaces, module boundaries

  `03-coding-guidelines.md`           C# conventions, dependency
                                      injection, error handling, naming

  `04-testing-strategy.md`            Unit, integration, simulation, and
                                      end-to-end testing

  `05-save-game-and-migrations.md`    Save slots, serialization,
                                      versioning, migration, recovery

  `06-build-and-deployment.md`        Build configurations, asset
                                      management, packaging, distribution
  -----------------------------------------------------------------------

Automated testing of the simulation engine should be a priority. Core
simulation logic should be testable independently of Unity rendering and
frame updates.

Illustrative test:

``` csharp
[Fact]
public void GuestCheckout_ShouldCreateHousekeepingTask()
{
    // Arrange
    var hotel = HotelTestFactory.CreateHotel();
    var guest = hotel.CheckIn(ReservationTestFactory.Create());

    // Act
    hotel.CheckOut(guest.Id);

    // Assert
    Assert.Contains(
        hotel.Tasks,
        task => task.Type == TaskType.Cleaning
    );
}
```

This illustrates the desired testing style; the final implementation
depends on the domain model.

### 3.6 Development planning and execution

Planning documents turn specifications into work that can be implemented
and tracked.

  -------------------------------------------------------------------------------------
  Document                              Scope                   Expected deliverable
  ------------------------------------- ----------------------- -----------------------
  `01-development-roadmap.md`           Phases, milestones,     Development roadmap
                                        dependencies,           
                                        sequencing              

  `02-epics-and-features.md`            Major development areas Epic backlog
                                        and feature breakdown   

  `03-user-stories.md`                  Player-focused          User story backlog
                                        requirements and        
                                        scenarios               

  `04-task-breakdown.md`                Technical tasks,        Development tasks
                                        dependencies,           
                                        estimates,              
                                        implementation notes    

  `05-milestones-and-release-plan.md`   MVP, alpha, beta,       Release plan
                                        release objectives      
  -------------------------------------------------------------------------------------

Example epic:

#### EPIC-001 --- Property Integration

**Objective:** Allow the player to discover and select real hotel
properties through Apaleo.

**Features**

-   FEAT-001: Apaleo authentication.
-   FEAT-002: Retrieve available properties.
-   FEAT-003: Display property details.
-   FEAT-004: Retrieve room types.
-   FEAT-005: Retrieve physical room information where supported.
-   FEAT-006: Import property data into the local game model.
-   FEAT-007: Cache property information for offline use.

**Example user story**

As a player, I want to browse available hotel properties so that I can
choose which hotel I want to manage.

**Acceptance criteria**

-   The player can authenticate with the configured Apaleo environment.
-   Available properties are displayed.
-   Selecting a property imports its supported information.
-   Imported information is stored locally.
-   The player can reopen the property without an active internet
    connection, subject to the cached data available.
-   API errors are communicated without corrupting local game data.

### 3.7 Quality assurance and release

This section defines how quality and completion are verified.

  -----------------------------------------------------------------------
  Document                            Scope
  ----------------------------------- -----------------------------------
  `01-quality-requirements.md`        Quality standards and measurable
                                      quality targets

  `02-performance-requirements.md`    Simulation performance, memory
                                      usage, loading, frame rate

  `03-acceptance-criteria.md`         Feature-level and release-level
                                      completion criteria

  `04-release-checklist.md`           Build verification, save
                                      compatibility, licensing, release
                                      preparation

  `05-known-issues.md`                Known bugs, limitations, deferred
                                      improvements
  -----------------------------------------------------------------------

------------------------------------------------------------------------

## 4. Development lifecycle

Documentation should be produced in the order that supports
implementation. Documents should not all be written in isolation before
development begins.

### Phase 0 --- Product discovery

**Objective:** Establish the game concept, player experience,
boundaries, and MVP.

Activities: - Define the product vision and target audience. - Define
the core gameplay loop. - Identify the main player actions and
progression. - Establish MVP scope and explicit exclusions. - Identify
assumptions and unresolved questions.

Deliverables: - Project charter. - Product vision. - Game Design
Document. - Scope and requirements. - Glossary.

### Phase 1 --- Apaleo discovery

**Objective:** Establish exactly which external data and capabilities
are available.

Activities: - Obtain and version the OpenAPI specification. - Parse
paths, operations, schemas, and security definitions. - Identify
property, room, room-type, inventory, and reservation-related
capabilities. - Inspect pagination, rate limits, errors, and
authentication. - Identify data ownership, caching, and licensing
constraints. - Map each relevant API capability to a game feature.

Deliverables: - Apaleo API analysis. - API capability matrix. -
Data-source analysis. - Technical feasibility assessment. - Risk
assessment.

### Phase 2 --- Architecture and domain design

**Objective:** Define a stable internal architecture before building the
main systems.

Activities: - Define domain entities, aggregates, relationships, and
invariants. - Define the provider abstraction and Apaleo adapter
boundary. - Define the local PMS subset. - Define persistence and
save-game strategy. - Design the simulation clock and event scheduler. -
Record important decisions as ADRs.

Deliverables: - System architecture. - Domain model. - Application
architecture. - Integration architecture. - Data architecture. -
Simulation architecture. - Architecture Decision Records.

### Phase 3 --- Core simulation prototype

**Objective:** Prove that the hotel simulation works independently of
the visual game.

Activities: - Implement game time and event scheduling. - Implement
properties, rooms, and room availability. - Implement guest profiles and
generation. - Implement local reservations and guest stays. - Implement
check-in and check-out. - Implement initial revenue and expense
calculations. - Implement local persistence and deterministic tests.

Deliverable: a testable simulation prototype, initially runnable without
the Unity presentation layer.

### Phase 4 --- External integration

**Objective:** Connect Apaleo and initialize a game using real property
information.

Activities: - Implement authentication. - Retrieve and select
properties. - Retrieve supported property, room-type, and room
information. - Map external DTOs to internal models. - Add error
handling, pagination, and caching. - Verify offline startup using
imported data.

Deliverable: working property discovery and local property
initialization.

### Phase 5 --- Unity gameplay implementation

**Objective:** Make the simulation playable and visible.

Activities: - Create the Unity project and assembly boundaries. -
Integrate the simulation engine. - Implement camera and hotel
visualization. - Implement building, room, and furniture presentation. -
Implement player-facing interfaces and interactions. - Display room and
operational states.

Deliverable: playable hotel-management prototype.

### Phase 6 --- Gameplay systems expansion

**Objective:** Build the broader management experience.

Activities: - Add employee recruitment and scheduling. - Add
housekeeping and maintenance workflows. - Add additional hotel
departments and services. - Add dynamic pricing and demand. - Add
reputation, satisfaction, and reviews. - Add events, seasonality,
competitors, and progression.

Deliverable: gameplay-complete alpha.

### Phase 7 --- AI, balancing, and polish

**Objective:** Improve expressiveness, usability, and game balance.

Activities: - Add guest and employee dialogue. - Generate reviews and
complaints from actual game state. - Add dynamic scenarios and
incidents. - Add animations, audio, tutorials, and feedback. - Balance
economy, demand, progression, and difficulty. - Ensure the game remains
functional when the AI provider is unavailable.

Deliverable: polished beta.

### Phase 8 --- Release preparation

**Objective:** Verify release quality and package the game.

Activities: - Fix critical and high-priority bugs. - Profile simulation
and rendering performance. - Verify save compatibility and migrations. -
Verify offline behavior and recovery. - Review asset, data, and
licensing requirements. - Produce and test release builds.

Deliverable: release candidate.

------------------------------------------------------------------------

## 5. Document priority and dependencies

Not every document needs to be completed immediately. Some must be
established before implementation; others should evolve alongside the
relevant systems.

  Document                      Priority   Timing
  ----------------------------- ---------- ---------------------------------
  Project foundation            Created    Baseline established
  Product vision and GDD        Critical   Before implementation
  Requirements and MVP scope    Critical   Before implementation
  Apaleo API analysis           Critical   Next discovery activity
  API capability matrix         Critical   After Swagger analysis
  Domain model                  Critical   Before core simulation
  System architecture           Critical   Before implementation
  Simulation design             Critical   Before core simulation
  Data architecture             High       Before persistence
  Individual gameplay systems   High       Before each system is developed
  Technical decisions           High       Continuously
  Development roadmap           High       Before implementation
  Testing strategy              High       Before implementation
  Release documentation         Medium     During later development

------------------------------------------------------------------------

## 6. Documentation governance

The following rules keep the documentation consistent and useful over
time.

### Rule 1 --- One source of truth

Each concept must have one authoritative document. For example,
reservation business rules belong in `reservation-management.md`, rather
than being independently maintained in several documents.

Other documents should link to the authoritative definition instead of
duplicating it.

### Rule 2 --- Traceability

Every feature should be traceable from its product requirement through
implementation and verification.

``` text
Product Requirement
       |
       v
Game System
       |
       v
Domain Model
       |
       v
Technical Design
       |
       v
Implementation Tasks
       |
       v
Tests and Acceptance Criteria
```

### Rule 3 --- Explicit architecture decisions

Important architectural decisions should be recorded as Architecture
Decision Records (ADRs).

Each ADR should contain: - Identifier and title. - Status. - Context and
problem. - Considered alternatives. - Decision. - Positive and negative
consequences. - References to related requirements or documents.

Suggested statuses: Proposed, Accepted, Rejected, Superseded.

### Rule 4 --- No invented API contracts

All Apaleo endpoints, request models, response models, authentication
details, and API capabilities must be verified against the actual
OpenAPI specification or official documentation.

If something has not been verified, mark it as **Pending verification**.

### Rule 5 --- Documentation evolves with implementation

When implementation changes an architectural decision, gameplay rule, or
system boundary, update the authoritative document as part of the same
task.

Documentation should describe the current intended behavior, not an
outdated design.

### Rule 6 --- Separate confirmed decisions from assumptions

Use consistent statuses:

-   **Confirmed:** explicitly agreed or verified.
-   **Proposed:** recommended but not yet approved.
-   **Pending:** requires investigation or a decision.
-   **Rejected:** considered and ruled out.
-   **Implemented:** verified in the codebase and tests.

### Rule 7 --- Keep documents actionable

Avoid writing long documents that only describe broad intentions.
Include concrete rules, examples, diagrams, data definitions, edge
cases, and acceptance criteria wherever appropriate.

### Rule 8 --- Record external dependencies

For every external dependency, document: - What data or capability it
provides. - Whether the game can operate without it. - Authentication
and configuration requirements. - Failure and recovery behavior. -
Licensing and usage constraints. - Caching and offline behavior.

------------------------------------------------------------------------

## 7. Immediate documentation backlog

The following is the recommended sequence for producing the first
actionable set of documents.

  ------------------------------------------------------------------------------------------
                  Order Document                          Purpose           Dependency
  --------------------- --------------------------------- ----------------- ----------------
                      1 `02-product-vision.md`            Finalize player   Existing project
                                                          experience, game  foundation
                                                          identity, and     
                                                          differentiators   

                      2 `03-game-design-document.md`      Define core loop, Product vision
                                                          progression,      
                                                          gameplay          
                                                          mechanics, and    
                                                          MVP experience    

                      3 `04-scope-and-requirements.md`    Turn vision into  Product vision
                                                          functional and    and GDD
                                                          non-functional    
                                                          requirements      

                      4 `01-apaleo-api-analysis.md`       Inspect the       Actual OpenAPI
                                                          actual Swagger    file
                                                          and identify      
                                                          relevant API      
                                                          capabilities      

                      5 `02-api-capability-matrix.md`     Map game features API analysis and
                                                          to external data  requirements
                                                          and local         
                                                          implementation    

                      6 `02-domain-model.md`              Define entities,  Requirements and
                                                          aggregates,       API findings
                                                          events,           
                                                          relationships,    
                                                          and invariants    

                      7 `06-simulation-architecture.md`   Design            Domain model
                                                          deterministic     
                                                          simulation, game  
                                                          time, and event   
                                                          processing        

                      8 `01-development-roadmap.md`       Create epics,     Prior documents
                                                          dependencies,     
                                                          milestones, and   
                                                          implementation    
                                                          order             
  ------------------------------------------------------------------------------------------

The backlog is intentionally sequenced. For example, the domain model
should not be finalized before the main requirements and external data
constraints are understood.

------------------------------------------------------------------------

## 8. Project-specific architectural principles

These principles should remain consistent across the documentation.

1.  **Real property data, fictional business operations.** Apaleo
    supplies the initial property information; the game owns its
    fictional guests, reservations, payments, employees, operations, and
    economy.
2.  **Provider independence.** The domain model must not depend on
    Apaleo-specific DTOs or generated API types.
3.  **Local-first gameplay.** After property initialization, the game
    should be playable offline to the extent supported by cached
    property data.
4.  **Deterministic simulation.** Use a controlled game clock, event
    scheduler, and seeded random generator so simulation behavior can be
    reproduced and tested.
5.  **Simulation independent of rendering.** Core business rules must
    not depend on Unity frame updates or GameObjects.
6.  **AI is not authoritative.** AI may produce dialogue, reviews, and
    scenario text, but must not own financial calculations or
    authoritative game state.
7.  **Local fictional transactions only.** Game actions must not create
    real reservations or charge real customers.
8.  **Versioned persistence.** Save games require schema versioning,
    migrations, and recovery considerations.
9.  **Testable systems.** Domain and simulation rules should be covered
    by automated tests.
10. **Incremental scope.** Build a playable MVP before investing in
    advanced content and polish.

------------------------------------------------------------------------

## 9. Definition of the first MVP

The first MVP should validate the central concept without attempting to
implement every tycoon feature.

### MVP capabilities

-   Connect to the configured Apaleo environment.
-   Discover and browse available properties.
-   Select a property.
-   Import supported property and room information.
-   Store imported data locally.
-   Generate fictional guests.
-   Create and manage local game reservations.
-   Assign guests to available rooms.
-   Support check-in and check-out.
-   Simulate payments and revenue locally.
-   Save and reload the game.
-   Reopen an initialized property without an active internet
    connection, within the limits of cached data.

### Explicit MVP exclusions

-   Real-world booking creation.
-   Real payment processing.
-   Importing personal guest information.
-   Multiplayer.
-   Advanced employee AI.
-   Complex construction and expansion systems.
-   Fully developed competitor simulation.
-   Extensive AI dialogue.
-   Full Apaleo API parity.

The MVP should prove that real property data can form the starting point
for a completely fictional hotel-management simulation.

------------------------------------------------------------------------

## 10. Recommended next step

Do not create all documents at once. Start with the product definition
and the actual Apaleo API discovery.

The immediate sequence should be:

1.  Finalize the product vision and core gameplay loop.
2.  Define MVP requirements and exclusions.
3.  Inspect the actual Swagger/OpenAPI specification.
4.  Produce the verified API capability matrix.
5.  Design the internal domain model and simulation architecture.
6.  Convert the approved design into epics, stories, and implementation
    tasks.

The most important input for the Apaleo discovery phase is the actual
Swagger JSON or YAML file. Until it is inspected, endpoint-level
mappings and exact API capabilities must remain unverified.
