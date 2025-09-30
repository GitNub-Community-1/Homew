
Category.CreateCategory("Tech");
Category.CreateCategory("News");


Post.CreatePost("Softclub News", "New course launched", 1);
Post.CreatePost("Tech Update", "Framework released", 1);


var allPosts = Post.GetPosts();
Console.WriteLine("All posts count: " + allPosts.Count);


var postsByName = Post.GetPostsByName("Softclub");
Console.WriteLine("Posts by name count: " + postsByName.Count);


var techPosts = Post.GetPostsByCategoryId(1);
Console.WriteLine("Tech posts count: " + techPosts.Count);


Post.DeletePost(1);
Console.WriteLine("Posts after deletion: " + Post.GetPosts().Count);
