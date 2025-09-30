using System;
using System.Collections.Generic;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }
}

public class PostRepository : GenericRepository<Post>
{
    private int nextId = 1;

    public void CreatePost(string title, string description, int categoryId)
    {
        var post = new Post
        {
            Id = nextId++,
            Title = title,
            Description = description,
            CategoryId = categoryId,
            CreatedAt = DateTime.Now
        };
        Add(post);
    }

    public List<Post> GetPosts() => GetAll();

    public Post GetPostById(int id) => GetById(id);

    public Post GetPostByName(string name) => Find(p => p.Title == name).FirstOrDefault();

    public List<Post> GetPostsByDate(DateTime date) => Find(p => p.CreatedAt.Date == date.Date);

    public List<Post> GetPostsByCategoryId(int categoryId) => Find(p => p.CategoryId == categoryId);

    public void DeletePost(int id) => Delete(id);
}
