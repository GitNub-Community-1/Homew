using System;
using System.Collections.Generic;
using System.Linq;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }

    private static List<Category> categories = new List<Category>();
    private static int nextId = 1;

    
    public static void CreateCategory(string name)
    {
        var category = new Category
        {
            Id = nextId++,
            Name = name,
            CreatedAt = DateTime.Now
        };
        categories.Add(category);
    }

    
    public static List<Category> GetCategories() => categories;

    
    public static Category GetCategoryById(int id) => categories.FirstOrDefault(c => c.Id == id);

    
    public static Category GetCategoryByName(string name) => categories.FirstOrDefault(c => c.Name == name);

        public static List<Category> GetCategoryByDate(DateTime date) => categories.Where(c => c.CreatedAt.Date == date.Date).ToList();

    
    public static void DeleteCategory(int id)
    {
        var category = GetCategoryById(id);
        if (category != null)
            categories.Remove(category);
    }
}
