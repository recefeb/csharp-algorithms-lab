using AlgorithmsLab.Core;
using Xunit;
using System;
using System.Linq;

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

    [Fact]
    public void RemoveAt_FirstItem_UpdatesHead()
    {
        var list = new MyLinkedList<string>();
        list.Add("a");
        list.Add("b");
        list.Add("c");

        list.RemoveAt(0);

        Assert.Equal(2, list.Count);
        Assert.Equal("b", list.Get(0));
        Assert.Equal("c", list.Get(1));
    }

    [Fact]
    public void RemoveAt_MiddleItem_LinksNeighbors()
    {
        var list = new MyLinkedList<string>();
        list.Add("a");
        list.Add("b");
        list.Add("c");

        list.RemoveAt(1);

        Assert.Equal(2, list.Count);
        Assert.Equal("a", list.Get(0));
        Assert.Equal("c", list.Get(1));
    }

    [Fact]
    public void RemoveAt_LastItem_ShrinksList()
    {
        var list = new MyLinkedList<string>();
        list.Add("a");
        list.Add("b");
        list.Add("c");

        list.RemoveAt(2);

        Assert.Equal(2, list.Count);
        Assert.Equal("b", list.Get(1));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void RemoveAt_InvalidIndex_Throws(int index)
    {
        var list = new MyLinkedList<int>();
        list.Add(10);
        list.Add(20);

        Assert.Throws<ArgumentOutOfRangeException>(() => list.RemoveAt(index));
    }

    [Fact]
    public void RemoveAt_OnlyItem_LeavesEmptyList()
    {
        var list = new MyLinkedList<int>();
        list.Add(7);

        list.RemoveAt(0);

        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Foreach_ReturnsItemsInInsertionOrder()
    {
        var list = new MyLinkedList<string>();
        list.Add("a");
        list.Add("b");
        list.Add("c");

        var result = new List<string>();
        foreach (var item in list)
        {
            result.Add(item);
        }

        Assert.Equal(new[] { "a", "b", "c" }, result);
    }

    [Fact]
    public void Foreach_OnEmptyList_ReturnsNothing()
    {
        var list = new MyLinkedList<int>();

        var result = list.ToList();

        Assert.Empty(result);
    }

    [Fact]
    public void Linq_WorksOnMyLinkedList()
    {
        var list = new MyLinkedList<int>();
        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.Add(4);

        var evens = list.Where(x => x % 2 == 0).ToList();

        Assert.Equal(new[] { 2, 4 }, evens);
    }

    [Fact]
    public void Clear_EmptiesTheList()
    {
        var list = new MyLinkedList<int>();
        list.Add(1);
        list.Add(2);

        list.Clear();

        Assert.Equal(0, list.Count);
        Assert.Empty(list);
    }
}