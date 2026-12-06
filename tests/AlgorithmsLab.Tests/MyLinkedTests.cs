using AlgorithmsLab.Core;
using Xunit;
using System;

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

    [Fact]
    public void Get_ReturnsItemsInInsertionOrder()
    {
        var list = new MyLinkedList<string>();
        list.Add("a");
        list.Add("b");
        list.Add("c");

        Assert.Equal("a", list.Get(0));
        Assert.Equal("b", list.Get(1));
        Assert.Equal("c", list.Get(2));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void Get_InvalidIndex_Throws(int index)
    {
        var list = new MyLinkedList<int>();
        list.Add(10);
        list.Add(20);
        list.Add(30);

        Assert.Throws<ArgumentOutOfRangeException>(() => list.Get(index));
    }
}