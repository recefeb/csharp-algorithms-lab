using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmsLab.Core;

public class MyLinkedList<T>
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
}
