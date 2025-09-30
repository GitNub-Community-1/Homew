using T1;
Cac<int>.Add(100, "item1");
Cac<int>.Add(200, "item2");
Cac<string>.Add("Hello", "greeting");
Cac<string>.Add("World", "planet");
Console.WriteLine("Get items:");
Cac<int>.Get("item1");       
Cac<string>.Get("greeting"); 

Cac<int>.Delete("item2");    

Console.WriteLine("\nAfter deletion:");
Cac<int>.Get("item2");       
Cac<int>.Get("item1");       