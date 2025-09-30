using System;
using System.Collections.Generic;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CategoryRepository : GenericRepository<Category>
{
    private int nextId = 1;

    public void CreateCategory(string name)
    {
        var category = new Category
        {
            Id = nextId++,
            Name = name,
            CreatedAt = DateTime.Now
        };
        Add(category);
    }

    public List<Category> GetCategories() => GetAll();

    public Category GetCategoryById(int id) => GetById(id);

    public Category GetCategoryByName(string name) => Find(c => c.Name == name).FirstOrDefault();

    public List<Category> GetCategoryByDate(DateTime date) => Find(c => c.CreatedAt.Date == date.Date);

    public void DeleteCategory(int id) => Delete(id);
}
