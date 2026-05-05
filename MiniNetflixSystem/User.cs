using System;
using System.Collections.Generic;

namespace MiniNetflixSystem
{
    public class User
    {
        private int _watchCount;
        private List<string> _watchedMovies;
        private List<string> _watchHistory;

        public string Name { get; set; }

        public int WatchCount
        {
            get { return _watchCount; }
        }

        public List<string> WatchHistory
        {
            get { return _watchHistory; }
        }

        public User(string name)
        {
            Name = name;
            _watchCount = 0;
            _watchedMovies = new List<string>();
            _watchHistory = new List<string>();
        }

        public void WatchMovie(Movie movie)
        {
            _watchCount++;
            _watchedMovies.Add(movie.Title);
            _watchHistory.Add($"{DateTime.Now}: Watched {movie.Title}");
        }

        public void RateMovie(Movie movie, int rate)
        {
            if (!_watchedMovies.Contains(movie.Title))
            {
                throw new Exception($"Cannot rate '{movie.Title}' without watching it first!");
            }

            if (rate < 1 || rate > 10)
            {
                throw new Exception("Rating must be between 1 and 10");
            }

            movie.Rating = rate;
            _watchHistory.Add($"{DateTime.Now}: Rated '{movie.Title}' {rate}/10");
        }

        public override string ToString()
        {
            return $"{Name} (Watched: {_watchCount} movies)";
        }
    }
}