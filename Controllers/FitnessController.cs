using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers
{
    [Authorize]
    public class FitnessController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public FitnessController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Fitness/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.WorkoutDate)
                .ToListAsync();

            var goals = await _context.Goals
                .Where(g => g.UserId == userId && !g.IsCompleted)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                UserName = user.FullName,
                TotalWorkouts = workouts.Count,
                TotalCaloriesBurned = workouts.Sum(w => w.CaloriesBurned),
                TotalMinutesExercised = workouts.Sum(w => w.DurationMinutes),
                RecentWorkouts = workouts.Take(5).ToList(),
                ActiveGoals = goals,
                WorkoutsByType = workouts.GroupBy(w => w.ExerciseType)
                    .ToDictionary(g => g.Key, g => g.Count()),
                CaloriesByDate = workouts
                    .Where(w => w.WorkoutDate >= DateTime.Now.AddDays(-30))
                    .GroupBy(w => w.WorkoutDate.Date)
                    .ToDictionary(g => g.Key, g => g.Sum(w => w.CaloriesBurned))
            };

            return View(viewModel);
        }

        // GET: Fitness/LogWorkout
        public IActionResult LogWorkout()
        {
            return View();
        }

        // POST: Fitness/LogWorkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogWorkout(WorkoutViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);

                var workout = new Workout
                {
                    UserId = userId!,
                    ExerciseType = model.ExerciseType,
                    DurationMinutes = model.DurationMinutes,
                    CaloriesBurned = model.CaloriesBurned,
                    WorkoutDate = model.WorkoutDate,
                    Notes = model.Notes,
                    Intensity = model.Intensity,
                    CreatedAt = DateTime.Now
                };

                _context.Workouts.Add(workout);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Workout logged successfully!";
                return RedirectToAction(nameof(Dashboard));
            }

            return View(model);
        }

        // GET: Fitness/WorkoutHistory
        public async Task<IActionResult> WorkoutHistory()
        {
            var userId = _userManager.GetUserId(User);

            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.WorkoutDate)
                .ToListAsync();

            return View(workouts);
        }

        // GET: Fitness/EditWorkout/5
        public async Task<IActionResult> EditWorkout(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            var workout = await _context.Workouts
                .FirstOrDefaultAsync(w => w.WorkoutId == id && w.UserId == userId);

            if (workout == null)
                return NotFound();

            var viewModel = new WorkoutViewModel
            {
                WorkoutId = workout.WorkoutId,
                ExerciseType = workout.ExerciseType,
                DurationMinutes = workout.DurationMinutes,
                CaloriesBurned = workout.CaloriesBurned,
                WorkoutDate = workout.WorkoutDate,
                Notes = workout.Notes,
                Intensity = workout.Intensity
            };

            return View(viewModel);
        }

        // POST: Fitness/EditWorkout/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditWorkout(int id, WorkoutViewModel model)
        {
            if (id != model.WorkoutId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                var workout = await _context.Workouts
                    .FirstOrDefaultAsync(w => w.WorkoutId == id && w.UserId == userId);

                if (workout == null)
                    return NotFound();

                workout.ExerciseType = model.ExerciseType;
                workout.DurationMinutes = model.DurationMinutes;
                workout.CaloriesBurned = model.CaloriesBurned;
                workout.WorkoutDate = model.WorkoutDate;
                workout.Notes = model.Notes;
                workout.Intensity = model.Intensity;

                _context.Update(workout);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Workout updated successfully!";
                return RedirectToAction(nameof(WorkoutHistory));
            }

            return View(model);
        }

        // POST: Fitness/DeleteWorkout/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteWorkout(int id)
        {
            var userId = _userManager.GetUserId(User);
            var workout = await _context.Workouts
                .FirstOrDefaultAsync(w => w.WorkoutId == id && w.UserId == userId);

            if (workout != null)
            {
                _context.Workouts.Remove(workout);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Workout deleted successfully!";
            }

            return RedirectToAction(nameof(WorkoutHistory));
        }
    }
}