using System;
using System.Collections.Generic;

namespace EventEase.Models
{
    public class EventModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
    }

    public static class MockEvents
    {
        public static List<EventModel> GetSample() => new List<EventModel>
        {
            new EventModel { Id = 1, Name = "Jazz Night", Date = DateTime.Now.AddDays(7), Location = "Main Hall", Description = "Smooth jazz evening", IsFavorite = false },
            new EventModel { Id = 2, Name = "Tech Meetup", Date = DateTime.Now.AddDays(14), Location = "Room 204", Description = "Local devs meetup", IsFavorite = true },
            new EventModel { Id = 3, Name = "Food Fest", Date = DateTime.Now.AddDays(30), Location = "City Square", Description = "Street food and music", IsFavorite = false }
        };
    }
}
