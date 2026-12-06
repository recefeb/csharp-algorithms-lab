using AlgorithmsLab.Core;
using Xunit;

namespace AlgorithmsLab.Tests;

public class MyLinkedListTests
{
    [Fact]
    public void NewList_HasCountZero()
    {
        var list = new MyLinkedList<int>();

        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Add_OneItem_CountBecomesOne()
    {
        var list = new MyLinkedList<int>();

        list.Add(5);

        Assert.Equal(1, list.Count);
    }

    [Fact]
    public void Add_ThreeItems_CountBecomesThree()
    {
        var list = new MyLinkedList<string>();

        list.Add("a");
        list.Add("b");
        list.Add("c");

        Assert.Equal(3, list.Count);
    }
}