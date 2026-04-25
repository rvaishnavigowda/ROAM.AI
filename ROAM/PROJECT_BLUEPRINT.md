# ROAM Project Blueprint

## Product Vision

ROAM is a personalized AI travel companion that helps users plan complete trips from start to finish.

The app should help a user:

- Choose where to go when they are unsure
- Build a practical itinerary
- Decide where to stay
- Discover food and local experiences
- Adjust the trip based on budget, mood, travel style, and preferences

ROAM is not just a chatbot and not just a food recommendation tool. It is a trip planning assistant that should feel friendly, useful, and personal.

## Core Problem

Planning a trip requires many decisions:

- Where should I go?
- How many days are enough?
- What should I do each day?
- Where should I stay?
- What should I eat?
- How do I keep this within budget?
- How do I avoid generic tourist traps?

ROAM should reduce decision fatigue by turning vague travel intent into a clear, personalized trip plan.

## Target User

The primary user is someone who wants help planning a trip but does not want to manually search across many apps and websites.

Example users:

- Students or young professionals planning budget trips
- Friends planning weekend getaways
- Solo travelers
- Couples planning short trips
- Food-focused travelers
- People who know their budget and mood but not the exact destination

## Product Principles

### 1. Decision Clarity

ROAM should give clear suggestions, not overwhelming lists.

Bad:

```text
Here are 25 places you can visit.
```

Good:

```text
For your 3-day relaxed Goa trip, stay in North Goa, spend Day 1 around Anjuna, Day 2 around Assagao and Vagator, and keep Day 3 light before departure.
```

### 2. Personalization First

The user's persona should affect every plan.

Examples:

- If the user hates expensive cafes, avoid them.
- If the user loves street food, include it.
- If the user prefers relaxed travel, avoid packed schedules.
- If the user dislikes crowds, suggest quieter alternatives.

### 3. Practical Over Perfect

The MVP should create useful plans even before real map, hotel, or booking integrations exist.

### 4. Structured Output

The backend should move toward structured JSON responses so the future frontend can render cards, days, hotel sections, food sections, and budget summaries cleanly.

### 5. Expand in Phases

Do not build everything at once. Start with a strong trip planning engine, then add real data and frontend polish later.

## MVP Scope

The first major backend version should support these flows:

### 1. User Persona

The user can set preferences once, and ROAM uses them in later trip planning.

Persona should include:

- Travel style
- Budget style
- Food preferences
- Hotel preferences
- Trip pace
- Interests
- Things to avoid

Example:

```json
{
  "travelStyle": "relaxed explorer",
  "budgetStyle": "budget",
  "foodPreference": "street food and local restaurants",
  "hotelPreference": "clean budget stays near main areas",
  "pace": "relaxed",
  "loves": "beaches, seafood, local markets",
  "hates": "expensive cafes, crowded tourist traps, early mornings"
}
```

### 2. Trip Planning

The user provides trip details, and ROAM returns a complete trip plan.

Input should include:

- Source city
- Destination
- Number of days
- Budget
- Number of travelers
- Dates, optional
- Interests
- Food preference
- Hotel preference
- Things to avoid

Example:

```json
{
  "sourceCity": "Bangalore",
  "destination": "Goa",
  "days": 3,
  "budget": 15000,
  "travelers": 2,
  "startDate": "2026-05-10",
  "interests": ["beaches", "food", "nightlife"],
  "foodPreference": "local seafood",
  "hotelPreference": "budget but clean",
  "avoid": ["crowded tourist traps", "expensive cafes"]
}
```

Output should include:

- Destination summary
- Estimated budget
- Best area to stay
- Day-wise itinerary
- Food suggestions
- Hotel area suggestions
- Local tips
- Assumptions and warnings

### 3. Destination Discovery

If the user does not know where to go, ROAM should suggest 3 destination options.

Example input:

```json
{
  "sourceCity": "Bangalore",
  "days": 4,
  "budget": 20000,
  "travelers": 2,
  "interests": ["mountains", "cafes", "relaxed trip"],
  "avoid": ["very crowded places"]
}
```

Expected behavior:

- Return exactly 3 destination suggestions
- Explain why each destination fits
- Include rough budget fit
- Mention best travel style for each option

### 4. Trip Refinement

After ROAM generates a trip, the user can refine it.

Examples:

```text
Make it cheaper.
```

```text
Add more food places.
```

```text
Make the itinerary more relaxed.
```

```text
Remove temples and add cafes.
```

Expected behavior:

- Update the existing trip plan
- Preserve useful previous context
- Explain what changed
- Avoid starting from scratch unless needed

## Out of Scope for MVP

Do not build these in the first version:

- Hotel booking
- Flight booking
- Payment handling
- Full maps UI
- Live distance calculations
- Real-time availability
- User accounts
- Complex social features
- Huge filter systems like marketplace apps

These can come later after the core planning experience works.

## Suggested Backend Structure

```text
Controllers/
  PersonaController.cs
  TripController.cs

Models/
  PersonaRequest.cs
  TripPlanRequest.cs
  TripPlanResponse.cs
  DestinationSuggestionRequest.cs
  DestinationSuggestionResponse.cs
  TripRefineRequest.cs
  ItineraryDay.cs
  ActivitySuggestion.cs
  FoodSuggestion.cs
  HotelSuggestion.cs

Services/
  OllamaService.cs
  PersonaService.cs
  TripPlanningService.cs
  PromptBuilder.cs
```

## Suggested API Endpoints

### Set Persona

```http
POST /api/persona
```

Stores the user's travel preferences.

### Plan Trip

```http
POST /api/trip/plan
```

Creates a full trip plan for a known destination.

### Suggest Destinations

```http
POST /api/trip/destinations
```

Suggests destination options when the user is unsure where to go.

### Refine Trip

```http
POST /api/trip/refine
```

Updates an existing trip plan based on a refinement message.

## Example Trip Plan Response Shape

```json
{
  "destination": "Goa",
  "summary": "A relaxed 3-day Goa trip focused on beaches, local food, and nightlife.",
  "estimatedBudget": "₹13,000-₹15,000",
  "bestStayArea": "Anjuna or Vagator for food, beaches, and nightlife access",
  "days": [
    {
      "day": 1,
      "title": "Arrival and North Goa beach evening",
      "morning": [
        {
          "name": "Travel to Goa",
          "description": "Arrive and check in without rushing the first half of the day.",
          "estimatedCost": "Depends on transport"
        }
      ],
      "afternoon": [
        {
          "name": "Anjuna Beach",
          "description": "A relaxed start with beach time and nearby cafes.",
          "estimatedCost": "₹300-₹600"
        }
      ],
      "evening": [
        {
          "name": "Vagator sunset",
          "description": "Good evening spot without making the day too packed.",
          "estimatedCost": "Free"
        }
      ],
      "food": [
        {
          "name": "Local seafood shack",
          "why": "Fits the user's local seafood preference.",
          "estimatedCost": "₹500-₹800 per person"
        }
      ]
    }
  ],
  "hotelSuggestions": [
    {
      "area": "Anjuna",
      "type": "Budget guesthouse or hostel private room",
      "why": "Good access to beaches and food without being too isolated.",
      "estimatedCost": "₹1,500-₹3,000 per night"
    }
  ],
  "foodSuggestions": [
    {
      "name": "Goan fish thali",
      "why": "Local, filling, and budget-friendly.",
      "estimatedCost": "₹250-₹500"
    }
  ],
  "tips": [
    "Rent a scooter only if you are comfortable riding.",
    "Keep one flexible evening because Goa plans often shift with weather and traffic."
  ],
  "assumptions": [
    "Budget does not include flights.",
    "Hotel availability is not checked in real time."
  ]
}
```

## Service Responsibilities

### OllamaService

Only responsible for communicating with Ollama.

It should not own business logic, persona rules, or trip planning decisions.

### PersonaService

Responsible for storing and returning the current user's persona.

For MVP, this can be in-memory.

Later, it can move to a database.

### PromptBuilder

Responsible for building consistent prompts for:

- Trip planning
- Destination discovery
- Trip refinement

It should inject:

- Persona
- User request
- Output format rules
- Safety and limitation rules

### TripPlanningService

Responsible for orchestrating trip planning:

- Accept request models
- Get persona
- Build prompt
- Call Ollama
- Return response

## Frontend Direction Later

The future frontend should feel cute, friendly, and calm.

Possible screens:

- Welcome / onboarding
- Persona setup
- Trip intent form
- Destination picker
- Day-wise itinerary view
- Food and hotel cards
- Refine chat panel

The frontend should not feel like a corporate dashboard. It should feel like a helpful travel companion.

## Build Phases

### Phase 1: Backend Foundation

- Fix persona persistence
- Add trip planning models
- Add trip planning endpoint
- Add prompt builder
- Return structured trip plans

### Phase 2: Destination Discovery

- Add destination suggestion request and response
- Return exactly 3 destination options
- Include budget fit, travel fit, and reasoning

### Phase 3: Trip Refinement

- Accept existing trip plan and refinement request
- Return updated trip plan
- Explain what changed

### Phase 4: Frontend MVP

- Build cute trip input screen
- Render trip plan cards
- Add persona setup
- Add refinement chat panel

### Phase 5: Real Data

- Add maps or places data
- Add hotel APIs or hotel search data
- Add distance and time estimates
- Reduce hallucinated places

## Current Project Status

The current backend is a small ASP.NET Core Web API.

Current pieces:

- `TravelController`
- `OllamaService`
- Basic chat request and response models
- Persona request model
- Ollama configuration in `appsettings.json`

Current gaps:

- Persona is not properly persistent yet
- Trip planning models do not exist yet
- Destination discovery does not exist yet
- Trip refinement does not exist yet
- Responses are still mostly plain AI text, not structured trip data

## Immediate Next Step

Redesign the current backend around the MVP structure:

1. Add `PersonaService`
2. Add trip planning models
3. Add `PromptBuilder`
4. Add `TripPlanningService`
5. Add `TripController`
6. Build and test `/api/trip/plan`

