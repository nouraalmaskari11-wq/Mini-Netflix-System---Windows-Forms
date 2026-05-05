namespace MiniNetflixSystem
{
    public class Movie
    {
        private int _rating;

        public string Title { get; set; }
        public string Genre { get; set; }

        public int Rating
        {
            get { return _rating; }
            set
            {
                if (value >= 1 && value <= 10)
                {
                    _rating = value;
                }
            }
        }

        public Movie(string title, string genre, int rating)
        {
            Title = title;
            Genre = genre;
            Rating = rating;
        }

        public override string ToString()
        {
            return $"{Title} ({Genre}) - Rating: {Rating}/10";
        }
    }
}