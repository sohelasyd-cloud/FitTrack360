using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers
{
    [Authorize]
    public class GoalsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public GoalsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Goals
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var goals = await _context.Goals
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.StartDate)
                .ToListAsync();

            return View(goals);
        }

        // GET: Goals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Goals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoalViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                
                var goal = new Goal
                {
                    UserId = userId!,
                    GoalName = model.GoalName,
                    Description = model.Description,
                    GoalType = model.GoalType,
                    TargetValue = model.TargetValue,
                    CurrentValue = model.CurrentValue,
                    StartDate = model.StartDate,
                    TargetDate = model.TargetDate,
                    IsCompleted = false
                };

                _context.Goals.Add(goal);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Goal created successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Goals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g => g.GoalId == id && g.UserId == userId);

            if (goal == null)
                return NotFound();

            var viewModel = new GoalViewModel
            {
                GoalId = goal.GoalId,
                GoalName = goal.GoalName,
                Description = goal.Description,
                GoalType = goal.GoalType,
                TargetValue = goal.TargetValue,
                CurrentValue = goal.CurrentValue,
                StartDate = goal.StartDate,
                TargetDate = goal.TargetDate,
                IsCompleted = goal.IsCompleted
            };

            return View(viewModel);
        }

        // POST: Goals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GoalViewModel model)
        {
            if (id != model.GoalId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                var goal = await _context.Goals
                    .FirstOrDefaultAsync(g => g.GoalId == id && g.UserId == userId);

                if (goal == null)
                    return NotFound();

                goal.GoalName = model.GoalName;
                goal.Description = model.Description;
                goal.GoalType = model.GoalType;
                goal.TargetValue = model.TargetValue;
                goal.CurrentValue = model.CurrentValue;
                goal.StartDate = model.StartDate;
                goal.TargetDate = model.TargetDate;
                goal.IsCompleted = model.IsCompleted;

                if (model.IsCompleted && !goal.IsCompleted)
                {
                    goal.CompletedDate = DateTime.Now;
                }

                _context.Update(goal);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Goal updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // POST: Goals/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g => g.GoalId == id && g.UserId == userId);

            if (goal != null)
            {
                _context.Goals.Remove(goal);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Goal deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Goals/UpdateProgress/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProgress(int id, double currentValue)
        {
            var userId = _userManager.GetUserId(User);
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g => g.GoalId == id && g.UserId == userId);

            if (goal != null)
            {
                goal.CurrentValue = currentValue;
                
                if (currentValue >= goal.TargetValue && !goal.IsCompleted)
                {
                    goal.IsCompleted = true;
                    goal.CompletedDate = DateTime.Now;
                    TempData["Success"] = "Congratulations! You've completed your goal!";
                }

                _context.Update(goal);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}