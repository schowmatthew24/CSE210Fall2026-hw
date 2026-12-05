using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Avengers Doomsday Trailer #33", "Marvel Entertainment", 177);
        video1.AddComment(new Comment("Jimmy", "I am beyond hyped for this movie!"));
        video1.AddComment(new Comment("Jack", "This better be good, I've been waiting a long time."));
        video1.AddComment(new Comment("Charly", "Is this safe to bring my kids to?"));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Top 5 Computers of 2026", "TechnoMan", 732);
        video2.AddComment(new Comment("Diana", "The 3rd computer looks amazing, just too overpriced."));
        video2.AddComment(new Comment("Garcia", "That ASUS gaming computer would be lovely for my son!"));
        video2.AddComment(new Comment("Jessie", "Good to know, none of these are in my budget: Darn ram is so expensive!"));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("How to Safely Open a Can of Tuna", "TunaLover", 140);
        video3.AddComment(new Comment("Jackson", "Very helpful, my wife didn't cut her finger this time haha."));
        video3.AddComment(new Comment("Penelope", "Yeah that was pretty satisfying not gonna lie."));
        video3.AddComment(new Comment("Nate", "Where could I buy tuna? I just moved to Idaho so hopefully there's some."));
        videos.Add(video3);

        // Iterate through the list and display details for each video
        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
        }
    }
}