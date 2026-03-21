# Single Linked List Operations in C#
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

## Overview
This repository contains a custom implementation of a generic Single Linked List (`Node<T>`) in C#. The code was developed as part of a laboratory assignment for the **Algorithms and Data Structures** university course. It solves a series of 8 specific algorithmic tasks designed to practice pointer manipulation and data structure management.

## Context and Purpose
The main goal of this project is to demonstrate a fundamental understanding of linked lists without relying on C#'s built-in `System.Collections.Generic.LinkedList<T>`. All operations are performed manually using custom nodes, references, and in-place memory manipulation.

## Core Architecture
The foundation of this implementation is a custom generic `Node<T>` class. It encapsulates the data and the reference to the next node in the sequence:

```csharp
public class Node<T>
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }

    public Node(T data, Node<T> next = null)
    {
        Data = data; 
        Next = next;
    }

    public override string ToString() => (this == null) ? "null" : $"{Data} -> ";
}
```

## Implemented Features
The code includes a robust test suite and implements the following 8 core operations:

1. **`PrintSingleLinkedList`** – Traverses the list and visually prints the nodes to the console.
2. **`AddAtEndOfSingleLinkedList`** – Appends a new element to the tail of the list using recursion.
3. **`CreateSingleLinkedList`** – Instantiates a complete linked list from an array of elements.
4. **`ReverseSingleLinkedList`** – Reverses the direction of the linked list in-place.
5. **`MoveLastNodeToFront`** – Detaches the final node and reattaches it as the new head of the list.
6. **`RemoveNodeAt`** – Deletes a node at a specified index position.
7. **`RemoveAllDuplicatesFromSortedLinkedList`** – Scans a sorted list and completely removes any nodes that have duplicate values (leaving only values that appeared exactly once).
8. **`DistinctElementsInLinkedList`** – Removes duplicate elements so that every value in the list appears exactly once.

## How to Run
The script is designed to run as a simple console application. Simply compile and execute the code. It includes a built-in `TestLinkedListFunctions()` method that automatically runs 8 test cases, outputting formatted and color-coded results to the console to verify the logic of each function.

## Technologies Used
* **Language:** C#
* **Concepts:** Generics (`<T>`), Recursion, In-place pointer manipulation, Memory management.

## License
This project is licensed under the [MIT License](LICENSE.md) - see the LICENSE.md file for details.
