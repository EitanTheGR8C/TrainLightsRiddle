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

`FindLength` uses the starting node as a marker:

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
| `Program.cs` | Entry point, random train creation, corrected `FindLength`, and the earlier `FindLengthOld` attempt. |
| `BinNodes.cs` | Generic `BinNode<T>` class with value, left and right references. |
| `BinNodesUtils.cs` | List utilities, including `BuildList` and `BuildCircular` overloads for boolean values. |

`FindLengthOld` is kept for comparison. It has an incorrect stopping condition and should not be used to count the train.

## Running the code

The repository currently contains C# source files, without a solution or project file. Add the three `.cs` files to a C# Console App project, replacing its generated entry-point code with this project's `Program.cs`, then build and run it.

In `Main`, change the argument to `CreateRandomTrain` to choose the number of cars:

```csharp
BinNode<bool> list = CreateRandomTrain(10);
int a = FindLength(list);
Console.WriteLine(a);
```

This example should print `10`, regardless of the initial light values. Use a non-negative train length.

The version reviewed for this README calls `CreateRandomTrain(0)`, so it is expected to print `0`. The ten-car example above is a suggested change, not the current `Main`.

## Useful checks

Use a fresh train for each check, since counting changes its values.

| Input | Expected length |
| --- | --- |
| Empty train (`null`) | 0 |
| One false node | 1 |
| Four true nodes | 4 |
| Two nodes: false, true | 2 |
| Five false nodes | 5 |

These are suggested test cases. They are not an automated test suite included in this repository.

## Complexity

For a valid circular doubly linked list of `n` nodes:

- Worst-case time: `O(n^2)`, when repeated walks are needed to clear false values.
- Extra space: `O(1)`, using only the incoming node reference and integer counters.

The method assumes both directions of the circle are linked correctly.

## Learning focus

Circular doubly linked lists, references, traversal, loop tracing, stopping conditions, and time complexity.
