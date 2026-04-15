# CSE 212 Data Structures in C#

This repository contains my coursework and practice projects for **CSE 212 – Programming with Data Structures** at **BYU-Idaho**.

The project is organized by week and covers the core data structures and problem-solving techniques built during the course, including:

- algorithm analysis and Big-O thinking
- stacks and queues
- sets and maps
- linked lists
- recursion
- binary search trees

## Repository Structure

```text
CSE212-Data-Structures-CSharp/
├── cse212-projects.sln
├── w01-algorithm-analysis/
├── w02-stacks-and-queues/
├── w03-sets-and-maps/
├── w04-linked-lists/
├── w05-recursion/
└── w06-trees/
```

Inside most weekly folders, you will find a structure similar to this:

- `analysis` – exercises focused on understanding algorithms and behavior
- `practice` – guided learning activities
- `examples` – teaching examples and reference implementations
- `assignments` – coding tasks and unit tests

## Topics by Week

### Week 1 — Algorithm Analysis
Work with arrays, searching, sorting, and performance comparison.

### Week 2 — Stacks and Queues
Practice FIFO/LIFO logic, queue variations, and priority queues.

### Week 3 — Sets and Maps
Solve problems using hash-based collections, counting, translation, and lookup logic.

### Week 4 — Linked Lists
Build and test linked list behavior from scratch.

### Week 5 — Recursion
Use recursive thinking for patterns, pathfinding, and problem decomposition.

### Week 6 — Trees
Implement and test tree structures, including binary search trees.

## Technologies Used

- **C#**
- **.NET**
- **MSTest** for unit testing
- **Visual Studio / VS Code**

## How to Run the Projects

Open the solution file:

```bash
dotnet build cse212-projects.sln
```

To run a specific project, move into its folder and run:

```bash
dotnet run
```

Example:

```bash
cd week-02-stacks-and-queues/assignments
dotnet run
```

## How to Run Tests

From a project folder that contains tests:

```bash
dotnet test
```

Example:

```bash
cd week-06-trees/assignments
dotnet test
```

## Notes

This repository reflects my learning process throughout the course. Some folders include starter files or guided practice, while others contain completed assignments and test-driven exercises.

## Author

**Svitlana Bradley**  
Software Development student at BYU-Idaho
