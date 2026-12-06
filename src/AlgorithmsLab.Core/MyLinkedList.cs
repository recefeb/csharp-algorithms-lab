using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmsLab.Core;

public class MyLinkedList<T>
{
    private Node<T>? head;
    public int Count { get; private set; }
}