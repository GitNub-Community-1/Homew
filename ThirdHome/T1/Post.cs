using System;
using System.Collections.Generic;
using System.Linq;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }

    private static List<Post> posts = new List<Post>();
    private static int nextId = 1;

    
    public static void CreatePost(string title, string description, int categoryId)
    {
        var post = new Post
        {
            Id = nextId++,
            Title = title,
            Description = description,
            CategoryId = categoryId,
            CreatedAt = DateTime.Now
        };
        posts.Add(post);
    }
    public static List<Post> GetPosts() => posts;

    
    public static Post GetPostById(int id) => posts.FirstOrDefault(p => p.Id == id);

    
    public static List<Post> GetPostsByName(string name) => posts.Where(p => p.Title.Contains(name)).ToList();

    
    public static List<Post> GetPostsByDate(DateTime date) => posts.Where(p => p.CreatedAt.Date == date.Date).ToList();

    
    public static List<Post> GetPostsByCategoryId(int categoryId) => posts.Where(p => p.CategoryId == categoryId).ToList();

    
    public static void DeletePost(int id)
    {
        var post = GetPostById(id);
        if (post != null)
            posts.Remove(post);
    }
}
