# Kruskal's Minimum Spanning Tree Visualizer

> C# implementation of Kruskal's MST algorithm using Disjoint Set (Union-Find) with path compression and union by rank, visualized step-by-step in a custom WinForms application built with GDI+.

---

## Overview

This project implements **Kruskal's algorithm** for finding the Minimum Spanning Tree (MST) of a weighted undirected graph. The solution consists of two projects:

- **Kruskal'sMSTAlgorithm** — A clean, generic C# implementation of the algorithm with no UI dependencies
- **KruskalVisualizer** — A WinForms application that visualizes the algorithm step by step using custom GDI+ rendering

The visualizer references the algorithm project without modifying a single line of its logic.

---

## What is a Minimum Spanning Tree?

A Minimum Spanning Tree is a subset of edges in a weighted undirected graph that:
- Connects all vertices together
- Contains no cycles
- Has the minimum possible total edge weight

**Real-world applications:** network design, road infrastructure optimization, electrical grid planning, cluster analysis.

---

## Features

- ✅ Generic graph model — works with any vertex type (`string`, `int`, custom objects)
- ✅ Step-by-step visualization — watch Kruskal's algorithm make decisions in real time
- ✅ Automatic circular layout — nodes arranged automatically regardless of graph size
- ✅ Custom GDI+ rendering — dark theme, anti-aliased edges, glow effect on MST edges
- ✅ Responsive layout — graph redraws correctly on window resize
- ✅ Preloaded sample graph — classic 9-node textbook example ready to run
- ✅ Status bar — shows current step, added edge, and running MST weight

---

## How to Run

### Requirements
- Windows OS
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 or later

### Steps
1. Clone the repository
   ```bash
   git clone https://github.com/YOUR_USERNAME/Kruskal-MST-Visualizer.git
   ```
2. Open `Kruskal'sMSTAlgorithm.sln` in Visual Studio
3. Right-click **KruskalVisualizer** → **Set as Startup Project**
4. Press **F5** to run

---

## Using the Visualizer

Enter edges in the text box using the format:
```
SOURCE DESTINATION WEIGHT
```

Example input (classic 9-node graph):
```
A B 4
A H 8
B C 8
C D 7
C F 4
C I 2
D E 9
F G 2
G H 1
G I 6
H I 7
```

| Button | Action |
|--------|--------|
| **Load Graph** | Parses the input and renders the full graph |
| **Next Step ▶** | Highlights the next MST edge added by Kruskal's algorithm |
| **Run All ⏩** | Completes the MST instantly |
| **Reset ↺** | Clears highlights and allows stepping through again |

---

## Project Structure

```
Kruskal'sMSTAlgorithm.sln
│
├── Kruskal'sMSTAlgorithm/        ← Algorithm project (no UI)
│   ├── Vertex.cs                 ← Generic vertex model
│   ├── Edge.cs                   ← Generic edge model
│   ├── Graph.cs                  ← Generic graph with Dictionary-based vertex store
│   ├── DisjointSet.cs            ← Union-Find with path compression & union by rank
│   ├── KruskalAlgorithm.cs       ← Kruskal's MST algorithm
│   ├── MstResult.cs              ← MST result wrapper
│   ├── IInputReader.cs           ← Input abstraction interface
│   ├── ScannerAdapter.cs         ← Console input adapter
│   └── Program.cs                ← Console entry point
│
└── KruskalVisualizer/            ← WinForms visualization project
    ├── GraphVisualizer.cs        ← Custom Panel with GDI+ rendering
    ├── VisualEdge.cs             ← Lightweight edge model for rendering
    ├── Form1.cs                  ← Main window and UI logic
    └── Program.cs                ← WinForms entry point
```

---

## Data Structures & Design Decisions

| Structure | Where | Why |
|-----------|-------|-----|
| `Dictionary<T, Vertex<T>>` | `Graph` | Guarantees one unique Vertex object per value. O(1) lookup by name |
| `Dictionary<Vertex<T>, Vertex<T>>` | `DisjointSet` | Replaces classic integer array — maps object to object for parent tracking |
| `Dictionary<Vertex<T>, int>` | `DisjointSet` | Rank tracking per vertex object. O(1) access |
| `PriorityQueue<Edge<T>, int>` | `Graph`, `KruskalAlgorithm` | Processes edges in ascending weight order. O(E log E) — optimal for Kruskal's |
| `List<Vertex<T>>` | `Graph.GetVertices()` | Uniqueness already guaranteed by Dictionary — List avoids redundant HashSet check |
| `List<Edge<T>>` | `Graph`, `KruskalAlgorithm`, `MstResult` | Sequential append and iteration. Simplest correct choice |
| `HashSet<VisualEdge>` | `GraphVisualizer` | O(1) Contains() check on every repaint — critical for smooth rendering |

---

## Architecture Highlights

**Separation of concerns** — The algorithm project has zero knowledge of WinForms. The visualizer references the algorithm, never the other way around.

**Adapter pattern** — `ScannerAdapter` adapts the raw `Console` API to the `IInputReader` interface, decoupling input source from graph construction.

**Dependency inversion** — `GraphConsoleReader` depends on `IInputReader`, not on `Console` directly. The input source is swappable without touching any other code.

**Defensive copying** — `GetVertices()`, `GetEdges()`, and `MstResult` all return copies of internal collections, protecting encapsulation.

**Generic design** — `Graph<T>`, `Vertex<T>`, `Edge<T>`, and `KruskalAlgorithm<T>` work with any non-null type, not just strings.

---

## Union-Find Optimizations

The `DisjointSet` class implements two classical optimizations:

**Path Compression** — After `Find()` locates the root, every visited vertex is connected directly to it. Future lookups become O(1).

**Union by Rank** — The shallower tree always attaches under the deeper one, preventing degeneration into a linked list.

Combined, these give an amortized complexity of **O(α(n))** — the inverse Ackermann function, effectively constant for any realistic input.

---

## Technologies

- **Language:** C# 13
- **Framework:** .NET 9
- **UI:** Windows Forms (WinForms)
- **Rendering:** GDI+ (`System.Drawing`)
- **IDE:** Visual Studio 2022

---

## License

This project is open source and available under the [MIT License](LICENSE).
