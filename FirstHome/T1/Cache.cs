using System;
namespace T1;

public static class Cac<T>
{
    private static List<(string key, T info)> list = new List<(string key, T info)>();
    public static void Add(T a, string k)
    {
        list.Add((k, a));
    }
    public static void Get(string k)
    {
        foreach (var item in list)
        {
            if (item.key == k)
            {
                System.Console.WriteLine($"Info: {item.info}, Key: {item.key}");
            }
        }
    }
    public static void Delete(string k)
    {
        list.RemoveAll(item => item.key == k);
        System.Console.WriteLine("Deleting finish sussefulli!");
    }
}