# Train Lights Riddle

A C# solution to the circular train lights puzzle using a circular doubly linked list.

## The puzzle

A train has a circular chain of cars. Each car has a light that may be on or off. Starting in one car, count the cars by moving left or right and changing the lights.

In this project, each car is a `BinNode<bool>`:

- `true` means the light is on.
- `false` means the light is off.
- `GetRight()` and `GetLeft()` give the neighboring nodes.

The counting method must use only its incoming node reference. It may change values, but must not change links, create extra node-reference variables, use recursion, or call helper methods that receive a node reference.

## How the solution works

`BinNodeUtils.FindLength` uses the starting node as a marker:

1. Set the starting node to `false`.
2. Move right at least once, then continue until reaching a `false` node. Count the steps.
3. Set that node to `true`.
4. Move left by exactly the same number of steps to return to the starting node.
5. If the starting node is now `true`, the walk reached the marker itself. Return the step count. Otherwise, repeat.

Each unsuccessful attempt turns another false node true. Eventually, the next false node is the starting marker, and the step count is the train length.

An empty train returns `0`. A one-node circle returns `1`.

**The method changes the stored light values.** After counting a valid non-empty circle, all values are `true`. The links remain unchanged.

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Entry point, five console checks, and the optional `CreateRandomTrain` helper. |
| `BinNodes.cs` | Generic `BinNode<T>` class with a value and left and right references. |
| `BinNodesUtils.cs` | List utilities, including `BuildList`, `ToCircular`, `BuildCircular` and `FindLength`. |

## Running the code

Add the three `.cs` files to a C# Console App project. Replace the generated entry-point code with this project's `Program.cs`, then build and run.

`Main` runs these checks by default. For each non-empty case, it builds a fresh linear list with `BuildList`, then calls `ToCircular` to link the first and last nodes before calling `FindLength`.

| Check | Expected length |
| --- | --- |
| Empty train (`null`) | 0 |
| One false node | 1 |
| Four true nodes | 4 |
| Two mixed nodes (`false`, `true`) | 2 |
| Five false nodes | 5 |

Each check prints its name and a boolean result. If all five pass, the final line is `All checks: True`.

To try random light values, use `CreateRandomTrain` inside `Program`. It returns a circular train directly, so do not call `ToCircular` on its result. For example, add these lines to `Main`:

```csharp
BinNode<bool> randomTrain = CreateRandomTrain(10);
Console.WriteLine(BinNodeUtils.FindLength(randomTrain)); // 10
```

Use a non-negative length. Use a fresh train for each starting light pattern, since counting changes the values.

## Complexity

For a valid circular doubly linked list of `n` nodes:

- Worst-case time: `O(n^2)`, when repeated walks are needed to turn the other lights on.
- Extra space: `O(1)`, using only the incoming node reference and integer counters.

The method assumes both directions of the circle are linked correctly.

## Learning focus

Circular doubly linked lists, references, traversal, loop tracing, stopping conditions, and time complexity.
