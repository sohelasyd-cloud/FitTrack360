namespace FitnessTracker.Models
{
    public class DashboardViewModel
    {
        public string UserName { get; set; } = string.Empty;
        
        public int TotalWorkouts { get; set; }
        
        public int TotalCaloriesBurned { get; set; }
        
        public int TotalMinutesExercised { get; set; }
        
        public List<Workout> RecentWorkouts { get; set; } = new List<Workout>();
        
        public List<Goal> ActiveGoals { get; set; } = new List<Goal>();
        
        public Dictionary<string, int> WorkoutsByType { get; set; } = new Dictionary<string, int>();
        
        public Dictionary<DateTime, int> CaloriesByDate { get; set; } = new Dictionary<DateTime, int>();
        
        public double AverageCaloriesPerWorkout 
        { 
            get 
            {
                return TotalWorkouts > 0 ? (double)TotalCaloriesBurned / TotalWorkouts : 0;
            }
        }
        
        public double AverageDurationPerWorkout 
        { 
            get 
            {
                return TotalWorkouts > 0 ? (double)TotalMinutesExercised / TotalWorkouts : 0;
            }
        }
        
        public int WorkoutsThisWeek { get; set; }
        
        public int WorkoutsThisMonth { get; set; }
    }
}