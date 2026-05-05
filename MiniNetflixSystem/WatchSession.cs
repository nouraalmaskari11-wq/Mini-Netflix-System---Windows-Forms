using System;

namespace MiniNetflixSystem
{
    public class WatchSession
    {
        public string UserName { get; set; }
        public string MovieTitle { get; set; }
        public DateTime WatchedAt { get; set; }

        public WatchSession(string userName, string movieTitle)
        {
            UserName = userName;
            MovieTitle = movieTitle;
            WatchedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{UserName} watched '{MovieTitle}' at {WatchedAt:HH:mm:ss}";
        }
    }
}