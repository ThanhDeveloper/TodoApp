# Implementation Plan: Todo Task Management

## Goal
Build a simple todo task management application in C# using .NET that supports creating, viewing, updating, deleting, and persisting tasks through JSON. The implementation will stay simple, follow solid principles, and include unit tests for each feature.

## What to do
1. Create a new branch named todo-task-management.
2. Define a TodoTask model with the properties Id, Title, IsCompleted, and DueDate.
3. Implement task management using an in-memory collection for CRUD operations.
4. Add a small persistence layer to load and save tasks from a JSON file.
5. Build a simple console-based user interface for task management.
6. Add unit tests using xUnit for create, view, update, delete, and persistence behavior.
7. Verify the solution by building and running the tests.

## How to do it
- Follow SOLID principles and keep each class focused on a single responsibility.
- Use OOP principles with a simple structure such as:
  - Models/TodoTask.cs for the domain model
  - Services/ITaskService.cs for the contract
  - Services/TodoService.cs for business logic
  - Services/JsonTaskStore.cs for file persistence
  - Program.cs for the console menu and user interaction
- Use an in-memory list to store tasks at runtime.
- Load tasks from a JSON file if it exists; otherwise create a new JSON file and initialize it with an empty list.
- Start with two sample tasks for testing purposes so the app has visible data on first run.
- Keep the console interface minimal and easy to understand.

## What to expect after implementation
- A console app that allows the user to create, view, update, and delete tasks.
- Tasks persist between runs through JSON storage.
- Unit tests confirm the core behavior of the app.
- The project remains easy to read, maintain, and extend in the future.
