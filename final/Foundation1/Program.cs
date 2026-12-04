
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create the first video
        Video video1 = new Video("How to Bake Cookies", "Sarah's Kitchen", 600);

        video1.AddComment(new Comment("Emily", "These cookies look amazing!"));
        video1.AddComment(new Comment("Jake", "I can't wait to try this recipe."));
        video1.AddComment(new Comment("Olivia", "Thanks for sharing!"));
        video1.AddComment(new Comment("Noah", "My family loved these cookies."));

        // Create the second video
        Video video2 = new Video("Top 10 Travel Destinations", "Travel With Me", 850);

        video2.AddComment(new Comment("Liam", "I want to visit Italy!"));
        video2.AddComment(new Comment("Emma", "Great recommendations."));
        video2.AddComment(new Comment("Mason", "This was really helpful."));

        // Create the third video
        Video video3 = new Video("Beginner Workout Routine", "Fitness Daily", 720);

        video3.AddComment(new Comment("Sophia", "This workout is perfect for beginners."));
        video3.AddComment(new Comment("Lucas", "I've been looking for something like this!"));
        video3.AddComment(new Comment("Ava", "Great workout!"));
        video3.AddComment(new Comment("Ethan", "Can't wait to try it tomorrow."));

        // Create a fourth video
        Video video4 = new Video("How to Learn C#", "Coding Academy", 950);

        video4.AddComment(new Comment("Isabella", "This helped me understand C#!"));
        video4.AddComment(new Comment("James", "Very easy to follow."));
        video4.AddComment(new Comment("Mia", "Thank you for the tutorial!"));

        // Put all videos into a list
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Display all videos and their comments
        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}
