<img width="1106" height="703" alt="Screenshot 2026-05-05 155322" src="https://github.com/user-attachments/assets/407bccaa-01c1-4dd5-a820-a804c3b50068" />


# 🎬 Mini Netflix System


**A simplified Netflix-like movie management system built with C# Windows Forms**


## 📖 Overview

**Mini Netflix System** is a desktop application that simulates a basic movie streaming platform. It allows users to:

- Browse available movies
- Watch movies (track watch count)
- Rate movies (with validation)
- View watch history
- Manage multiple users

This project demonstrates **Object-Oriented Programming (OOP)** principles in C# including:
- Classes and Objects
- Properties (get/set)
- Encapsulation (private fields)
- Constructors
- Validation logic

---

## ✨ Features

### Core Features

| Feature | Description |
|---------|-------------|
| 🎬 **Movie Management** | Display list of movies with titles, genres, and ratings |
| 👤 **User Management** | Add and select users for the system |
| ▶️ **Watch Movies** | Users can watch movies (increases watch count) |
| ⭐ **Rate Movies** | Rate movies from 1-10 after watching |
| 📜 **Watch Sessions** | Track all watching activities with timestamps |
| 📊 **Watch Count** | Display total movies watched per user |
| 📋 **Watch History** | View detailed history of all user activities |

### Validation Rules

- **Rating Validation**: Movie ratings must be between 1 and 10
- **Rate Before Watch Prevention**: Users cannot rate movies without watching them first
- **Duplicate User Prevention**: Cannot add users with duplicate names
