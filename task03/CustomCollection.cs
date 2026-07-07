using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace task03;

public class CustomCollection<T> : IEnumerable<T>
{
    private readonly List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public bool Remove(T item)
    {
        return _items.Remove(item);
    }

    public int Count => _items.Count;

    // Стандартный итератор (прямой обход)
    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    // Не-generic версия для IEnumerable
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    // Итератор для обратного обхода (yield return)
    public IEnumerable<T> GetReverseEnumerator()
    {
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    // Генератор числовой последовательности
    public static IEnumerable<int> GenerateSequence(int start, int count)
    {
        if (count <= 0)
            yield break;

        for (int i = 0; i < count; i++)
        {
            yield return start + i;
        }
    }

    // Фильтрация + сортировка через LINQ
    public IEnumerable<T> FilterAndSort(Func<T, bool> predicate, Func<T, IComparable> keySelector)
    {
        return _items.Where(predicate).OrderBy(keySelector);
    }
}