using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace AlgorithmsLab.Core;

public class MyLinkedList<T> : IEnumerable<T>
{
    private Node<T>? head;
    public int Count { get; private set; }

    public void Add(T value)
    {
        var newNode = new Node<T>(value);

        if (head == null)
        {
            head = newNode;
        }
        else
        {
            var current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = newNode;
        }
        Count++;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        Node<T> current = head!;
        for (int i = 0; i < index; i++)
        {
            current = current.Next!;
        }
        return current.Value;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        if (index == 0)
        {
            head = head!.Next;
        }
        else
        {
            Node<T> previous = head!;
            for (int i = 0; i < index - 1; i++)
            {
                previous = previous.Next!;
            }

            previous.Next = previous.Next!.Next;
        }
        Count--;
    }

    public IEnumerator<T> GetEnumerator()
    {
        var current = head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Clear()
    {
        head = null;
        Count = 0;
    }
}
