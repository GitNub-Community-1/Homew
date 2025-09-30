using System;
using System.Collections.Generic;
using System.Linq;

public interface IRepository<T>
{
    void Add(T item);
    List<T> GetAll();
    T GetById(int id);
    List<T> Find(Func<T, bool> predicate);
    void Delete(int id);
}

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }

    public T GetById(int id)
    {
        return items.FirstOrDefault(item =>
        {
            var prop = item.GetType().GetProperty("Id");
            return prop != null && (int)prop.GetValue(item) == id;
        });
    }

    public List<T> Find(Func<T, bool> predicate)
    {
        return items.Where(predicate).ToList();
    }

    public void Delete(int id)
    {
        var item = GetById(id);
        if (item != null)
            items.Remove(item);
    }
}
