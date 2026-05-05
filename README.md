
عطيني ريدمي كامل متكامل ومختصر
🎬 Mini Netflix System
<div align="center">
Mini Netflix System - A simplified movie management system built with C# Windows Forms

https://img.shields.io/badge/C%2523-239120?style=flat&logo=c-sharp&logoColor=white
https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white
https://img.shields.io/badge/Windows%2520Forms-0078D4?style=flat&logo=windows&logoColor=white

</div>
📝 About The Project
This project is a Mini Netflix System that demonstrates Object-Oriented Programming (OOP) concepts in C#. It allows users to browse movies, watch them, rate them, and track their watch history.

✨ Features
Feature	Description
🎬 Movies	Browse movies with titles, genres, and ratings
👤 Users	Add and select multiple users
▶️ Watch	Watch movies and track watch count
⭐ Rate	Rate movies (1-10) after watching
📜 History	View complete watch history with timestamps
🔒 Validation	Prevent rating without watching + input validation
🏗️ Class Structure
text
┌─────────────┐     ┌─────────────┐     ┌─────────────────┐
│    Movie    │     │    User     │     │  WatchSession   │
├─────────────┤     ├─────────────┤     ├─────────────────┤
│ -Title      │     │ -Name       │     │ -UserName       │
│ -Genre      │     │ -WatchCount │     │ -MovieTitle     │
│ -Rating     │     ├─────────────┤     │ -WatchedAt      │
├─────────────┤     │ +WatchMovie │     ├─────────────────┤
│ +Movie()    │     │ +RateMovie  │     │ +WatchSession() │
└─────────────┘     └─────────────┘     └─────────────────┘
💻 Installation
bash
# Clone the repository
git clone https://github.com/yourusername/MiniNetflixSystem.git

# Open with Visual Studio
start MiniNetflixSystem.sln

# Build and run (F5)
Requirements: Visual Studio 2022+ | .NET Framework 4.7.2+

🎮 How To Use
Add User → Enter name → Click "ADD USER"

Select User → Choose from dropdown

Watch Movie → Select movie → Click "WATCH"

Rate Movie → Select movie → Choose rating (1-10) → Click "RATE"

View History → Click "SHOW WATCH HISTORY"

⚠️ Note: You must watch a movie before rating it!

📁 Project Files
text
MiniNetflixSystem/
├── Form1.cs              # Main logic & events
├── Form1.Designer.cs     # UI design
├── Movie.cs              # Movie class
├── User.cs               # User class  
├── WatchSession.cs       # Session class
└── Program.cs            # Entry point
🔧 Key Code Examples
Movie Class (with validation)
csharp
public class Movie
{
    private int _rating;  // Private field
    
    public int Rating
    {
        get { return _rating; }
        set
        {
            if (value >= 1 && value <= 10)  // Validation
                _rating = value;
        }
    }
}
User Class (read-only WatchCount)
csharp
public class User
{
    private int _watchCount;
    
    public int WatchCount
    {
        get { return _watchCount; }  // Read-only
    }
    
    public void WatchMovie(Movie movie)
    {
        _watchCount++;  // Increases only from inside
    }
}
🖥️ Sample Output
text
=== Mini Netflix System ===

Available Movies:
  Inception (Sci-Fi) - Rating: 9/10
  The Dark Knight (Action) - Rating: 10/10

Ali is watching Inception
Ali is watching The Dark Knight

Total movies watched: 2

Ali rated 'Inception' 10/10
Ali rated 'The Dark Knight' 9/10

Watch History:
  1. 14:30:25 - Watched: Inception
  2. 14:32:10 - Watched: The Dark Knight
  3. 14:35:00 - Rated: Inception 10/10
