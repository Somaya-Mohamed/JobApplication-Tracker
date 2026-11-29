# Job Application Tracker

A C# Console Application that simulates a job portal system, allowing companies and recruiters to manage job vacancies while candidates browse and apply for available opportunities.

The project was developed incrementally across two sprints, focusing on C# fundamentals, object-oriented programming, generic programming, collections, delegates, lambda expressions, and event-driven programming.

## Project Overview

Job Application Tracker simulates a simplified job portal workflow:

- Companies register and wait for admin approval before publishing jobs.
- Recruiters manage job vacancies associated with their companies.
- Candidates can apply for open jobs published by approved companies.
- The system validates business rules and prevents invalid or duplicate operations.
- Event-driven notifications respond to important business operations.

All application data is stored in memory and is reset whenever the application restarts.

## Features

### Companies
- Add, update, list, and remove companies.
- Manage company statuses: Pending, Approved, and Rejected.
- Filter companies by status.
- Undo the most recent company status change using a Stack.
- Restrict job creation to approved companies.
- Raise an event when a company is approved.

### Recruiters
- Add, update, list, and remove recruiters.
- Associate recruiters with existing companies.

### Jobs
- Add, update, list, search, and remove jobs.
- Retrieve jobs by ID using a Dictionary.
- Search jobs by title keyword and minimum salary.
- Combine multiple search filters.
- Sort jobs by salary (ascending or descending) and title.
- Keep the Jobs DataStore and Dictionary synchronized.
- Prevent removing jobs that have existing applications.

### Candidates
- Add, update, list, and remove candidates.
- Prevent duplicate email addresses.
- Perform case-insensitive email comparison using a HashSet.

### Applications
- Apply for open jobs.
- Validate candidate and job existence.
- Allow applications only for jobs belonging to approved companies.
- Prevent duplicate applications by the same candidate for the same job.
- Manage application statuses.
- Keep the applied-jobs HashSet synchronized when applications are removed.
- Raise events when applications are submitted or their statuses change.

### Event-Driven Notifications
- Define strongly typed events using `EventHandler<TEventArgs>`.
- Create custom EventArgs classes to carry event data.
- Subscribe to events using named methods and lambda expressions.
- Support event subscription and unsubscription.
- Notify subscribers about company approval, application submission, and application status changes.
- Isolate subscriber exceptions using `GetInvocationList()` and individual try/catch blocks, ensuring that one failing subscriber does not prevent the remaining subscribers from executing.

### Console User Interface
- Main menu and separate menus for each entity.
- Colored titles, prompts, success messages, warnings, and errors.
- Centralized console formatting through `ConsolePrinter`.
- Safe input handling for integers, decimals, text, Boolean values, and enum values.

## Technologies & Concepts

- C# and .NET
- Object-Oriented Programming (OOP)
- Interfaces and Generic Constraints
- Generic DataStore
- Collections: List, Dictionary, HashSet, and Stack
- IEnumerable and yield return
- Delegates: Func, Action, Predicate, and Comparison
- Lambda Expressions
- Events and `EventHandler<TEventArgs>`
- Custom EventArgs
- Event Subscription and Unsubscription
- Multicast Delegates and GetInvocationList
- Exception Handling
- In-memory Data Storage
- Service-based Code Organization
- Searching and Sorting without LINQ
- Console Input Validation

## Project Structure

```text
JobApplicationTracker/
├── Data/
│   ├── AppData.cs
│   ├── DataSeeder.cs
│   └── DataStore.cs
├── Enums/
│   ├── ApplicationStatus.cs
│   └── CompanyStatus.cs
├── Events/
│   ├── ApplicationStatusChangedEventArgs.cs
│   ├── ApplicationSubmittedEventArgs.cs
│   └── CompanyApprovedEventArgs.cs
├── Helpers/
│   ├── ConsolePrinter.cs
│   └── EventRaiser.cs
├── Interfaces/
│   └── IEntity.cs
├── Models/
│   ├── Application.cs
│   ├── Candidate.cs
│   ├── Company.cs
│   ├── Job.cs
│   └── Recruiter.cs
├── Practice/
│   ├── Collections.cs
│   ├── GenericMethods.cs
│   ├── Delegates_LambdaExp.cs
│   └── Events.cs
├── Services/
│   ├── ApplicationService.cs
│   ├── CandidateService.cs
│   ├── CompanyService.cs
│   ├── JobService.cs
│   ├── RecruiterService.cs
│   └── NotificationService.cs
├── UI/
│   └── ConsoleUI.cs
└── Program.cs
```

## Getting Started

### Prerequisites

- Visual Studio or another C# IDE.
- A .NET SDK compatible with the project's target framework.

### Clone the Repository

```bash
git clone https://github.com/Somaya-Mohamed/JobApplication-Tracker.git
```

### Run the Application

1. Open the cloned project or solution in Visual Studio.
2. Build the solution.
3. Run the application.

The application automatically seeds initial data when it starts. No database configuration is required.

## Development Sprints

### Sprint 1 — Core Console Application

- Implemented models, enums, and the IEntity interface.
- Built a reusable generic DataStore.
- Added initial seed data.
- Implemented CRUD operations for the main entities.
- Used Dictionary for job lookup by ID.
- Used HashSet for case-insensitive candidate email uniqueness and duplicate application prevention.
- Used Stack to undo company status changes.
- Implemented business-rule validation.
- Built console menus and formatted output.
- Added safe console input handling.

### Sprint 2 — Advanced C# and Application Workflows

- Practiced and implemented delegates: Func, Action, Predicate, and Comparison.
- Applied lambda expressions.
- Implemented job searching and sorting using delegates and collections without LINQ.
- Added company approval workflow and status management.
- Implemented application submission and status update workflows.
- Strengthened duplicate application protection.
- Implemented event-driven notifications using EventHandler and custom EventArgs.
- Practiced named handlers, lambda subscriptions, and unsubscription.
- Implemented safe event raising with independent subscriber exception handling.

## Git Workflow

Check the current working tree:

```bash
git status
```

Stage and commit changes:

```bash
git add .
git commit -m "Describe the completed change"
```

Push commits to GitHub:

```bash
git push
```

### Sprint Tags

Create and push a tag after completing a sprint:

```bash
git tag sprint-1
git push origin sprint-1
```

For Sprint 2:

```bash
git tag sprint-2
git push origin sprint-2
```

## Important Notes

- The application uses in-memory storage; data is not persisted after the application closes.
- No database or Entity Framework is used in this console version.
- LINQ is intentionally not used in the project implementation.
- The project is organized into separate models, data, services, helpers, and UI layers to keep responsibilities clear.

---

**Job Application Tracker — Sprint 1 & Sprint 2**
