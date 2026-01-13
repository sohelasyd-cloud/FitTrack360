# 🏋️ FitTrack360 - Complete Fitness Tracking Application

![FitTrack360](wwwroot/images/logo.png)

A modern, full-featured fitness tracking web application built with ASP.NET Core MVC. Track your workouts, set fitness goals, connect with friends, and achieve your health objectives with AI-powered assistance.

## ✨ Features

### 🎯 Core Features
- **User Authentication** - Secure login and registration with ASP.NET Core Identity
- **Workout Logging** - Track exercises, duration, calories burned, and intensity
- **Goal Management** - Set and monitor fitness goals with progress tracking
- **Dashboard Analytics** - Visual charts and statistics of your progress
- **Social Features** - Connect with friends and stay motivated together
- **AI Chatbot** - Get instant help and guidance from FitBot AI assistant

### 🎨 UI/UX Features
- **Dark Mode** - Easy toggle between light and dark themes
- **Responsive Design** - Works perfectly on desktop, tablet, and mobile
- **Modern UI** - Clean, professional interface with smooth animations
- **Real-time Progress** - Interactive charts and progress bars
- **Smart Notifications** - Success and error alerts with auto-dismiss

## 🛠️ Tech Stack

### Backend
- **Framework**: ASP.NET Core 8.0 MVC
- **ORM**: Entity Framework Core 8.0
- **Database**: SQLite
- **Authentication**: ASP.NET Core Identity

### Frontend
- **UI Framework**: Bootstrap 5.3
- **Charts**: Chart.js 4.4
- **Icons**: Font Awesome 6.4
- **Fonts**: Google Fonts (Poppins)
- **JavaScript**: Vanilla JS (ES6+)

## 📦 Installation & Setup

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 / VS Code / Rider
- Git

### Clone the Repository
```bash
git clone https://github.com/YOUR_USERNAME/FitTrack360.git
cd FitTrack360
```

### Install Dependencies
```bash
dotnet restore
```

### Database Setup
```bash
# Create database migrations
dotnet ef migrations add InitialCreate

# Apply migrations to database
dotnet ef database update
```

### Run the Application
```bash
dotnet run
```

The application will be available at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

## 📁 Project Structure

```
FitTrack360/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── FitnessController.cs
│   ├── GoalsController.cs
│   ├── HomeController.cs
│   └── SocialController.cs
├── Models/              # Data Models & ViewModels
│   ├── User.cs
│   ├── Workout.cs
│   ├── Goal.cs
│   ├── Friendship.cs
│   └── [ViewModels]/
├── Views/               # Razor Views
│   ├── Account/
│   ├── Fitness/
│   ├── Goals/
│   ├── Social/
│   ├── Home/
│   └── Shared/
├── Data/                # Database Context
│   └── ApplicationDbContext.cs
├── wwwroot/             # Static Files
│   ├── css/
│   ├── js/
│   └── images/
├── Migrations/          # EF Core Migrations
└── Properties/          # Launch Settings
```

## 🚀 Usage

### Register New Account
1. Navigate to the Register page
2. Fill in your details (Name, Email, Password, Date of Birth)
3. Click "Register"
4. You'll be redirected to the Dashboard

### Log Workout
1. Click "Log Workout" in the navigation menu
2. Select exercise type (Running, Cycling, Weight Training, etc.)
3. Enter duration in minutes
4. Add calories burned
5. Set intensity level (Low, Medium, High)
6. Add optional notes
7. Click "Log Workout"

### Set Fitness Goals
1. Navigate to "Goals" section
2. Click "Create New Goal"
3. Enter goal name and description
4. Choose goal type (Weight, Calories, Workout Frequency, etc.)
5. Set target value and date
6. Track your progress on the Goals page

### Connect with Friends
1. Go to "Community" section
2. Click "Find Friends"
3. Search by name or email
4. Send friend requests
5. Accept incoming requests in "Friend Requests"

## 🎨 Features Showcase

### Dark Mode
Toggle between light and dark themes using the moon/sun icon in the top-right corner. Your preference is automatically saved.

### AI Chatbot
Click the chatbot icon (bottom-right) to:
- Get help with logging workouts
- Learn how to set goals
- Find instructions for adding friends
- View progress tips
- Ask general questions

### Dashboard
Your central hub featuring:
- Total workouts count
- Total calories burned
- Total minutes exercised
- Recent workouts table
- Active goals with progress bars
- Interactive charts (workout types, calories over time)

## 🔐 Security Features

- Password hashing with ASP.NET Core Identity
- Anti-forgery tokens on all forms
- Secure authentication cookies
- HTTPS enforcement in production
- XSS protection
- CSRF protection

## 📊 Database Schema

### Main Tables
- **AspNetUsers** - User accounts and profiles
- **Workouts** - Exercise records
- **Goals** - Fitness goals and targets
- **Friendships** - Social connections

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Your Name**
- GitHub: [@YourUsername](https://github.com/YourUsername)
- Email: your.email@example.com

## 🙏 Acknowledgments

- Bootstrap team for the amazing UI framework
- Chart.js for beautiful charts
- Font Awesome for icons
- ASP.NET Core team for the excellent framework

## 📞 Support

If you have any questions or run into issues, please:
1. Check the [Issues](https://github.com/YOUR_USERNAME/FitTrack360/issues) page
2. Create a new issue if your problem isn't already listed
3. Contact me via email

---

⭐ **Star this repo if you find it helpful!** ⭐

**Made with ❤️ and 💪 by Your Name**