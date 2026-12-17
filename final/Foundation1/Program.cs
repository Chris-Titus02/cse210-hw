using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Cooking a Steak in a Cast Iron Pan", "Chef Mike", 540);
        video1.AddComment(new Comment("Sarah", "This looks so good!"));
        video1.AddComment(new Comment("Jake", "What brand of pan is that?"));
        video1.AddComment(new Comment("Emily", "I tried this last night and it worked great."));
        videos.Add(video1);

        Video video2 = new Video("Top 5 Running Shoes of the Year", "Run Fast", 720);
        video2.AddComment(new Comment("Tyler", "I love the second pair."));
        video2.AddComment(new Comment("Megan", "Can you review trail shoes next?"));
        video2.AddComment(new Comment("Chris", "Great list, very helpful."));
        videos.Add(video2);

        Video video3 = new Video("Building a Gaming PC", "Tech Tom", 1260);
        video3.AddComment(new Comment("Ben", "What graphics card did you use?"));
        video3.AddComment(new Comment("Anna", "Nice cable management."));
        video3.AddComment(new Comment("Josh", "This helped me build my first PC."));
        video3.AddComment(new Comment("Lily", "How much did it cost in total?"));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    }
}
