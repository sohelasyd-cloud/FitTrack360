using FitnessTracker.Data;
using FitnessTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers
{
    [Authorize]
    public class SocialController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public SocialController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Social
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            
            // Get accepted friendships where current user is either requester or receiver
            var friendships = await _context.Friendships
                .Where(f => (f.RequesterId == userId || f.ReceiverId == userId) 
                       && f.Status == "Accepted")
                .Include(f => f.Requester)
                .Include(f => f.Receiver)
                .ToListAsync();

            return View(friendships);
        }

        // GET: Social/FindFriends
        public async Task<IActionResult> FindFriends(string? searchTerm)
        {
            var userId = _userManager.GetUserId(User);
            
            var users = await _userManager.Users
                .Where(u => u.Id != userId)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                users = users.Where(u => 
                    u.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    u.Email!.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.SearchTerm = searchTerm;
            return View(users);
        }

        // POST: Social/SendFriendRequest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendFriendRequest(string receiverId)
        {
            var requesterId = _userManager.GetUserId(User);

            // Check if friendship already exists
            var existingFriendship = await _context.Friendships
                .FirstOrDefaultAsync(f => 
                    (f.RequesterId == requesterId && f.ReceiverId == receiverId) ||
                    (f.RequesterId == receiverId && f.ReceiverId == requesterId));

            if (existingFriendship != null)
            {
                TempData["Error"] = "Friend request already exists or you're already friends.";
                return RedirectToAction(nameof(FindFriends));
            }

            var friendship = new Friendship
            {
                RequesterId = requesterId!,
                ReceiverId = receiverId,
                Status = "Pending",
                RequestedAt = DateTime.Now
            };

            _context.Friendships.Add(friendship);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Friend request sent!";
            return RedirectToAction(nameof(FindFriends));
        }

        // GET: Social/Requests
        public async Task<IActionResult> Requests()
        {
            var userId = _userManager.GetUserId(User);
            
            var requests = await _context.Friendships
                .Where(f => f.ReceiverId == userId && f.Status == "Pending")
                .Include(f => f.Requester)
                .ToListAsync();

            return View(requests);
        }

        // POST: Social/AcceptRequest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptRequest(int friendshipId)
        {
            var userId = _userManager.GetUserId(User);
            var friendship = await _context.Friendships
                .FirstOrDefaultAsync(f => f.FriendshipId == friendshipId && f.ReceiverId == userId);

            if (friendship != null)
            {
                friendship.Status = "Accepted";
                friendship.AcceptedAt = DateTime.Now;
                _context.Update(friendship);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Friend request accepted!";
            }

            return RedirectToAction(nameof(Requests));
        }

        // POST: Social/RejectRequest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int friendshipId)
        {
            var userId = _userManager.GetUserId(User);
            var friendship = await _context.Friendships
                .FirstOrDefaultAsync(f => f.FriendshipId == friendshipId && f.ReceiverId == userId);

            if (friendship != null)
            {
                _context.Friendships.Remove(friendship);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Friend request rejected.";
            }

            return RedirectToAction(nameof(Requests));
        }

        // POST: Social/RemoveFriend
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFriend(int friendshipId)
        {
            var userId = _userManager.GetUserId(User);
            var friendship = await _context.Friendships
                .FirstOrDefaultAsync(f => f.FriendshipId == friendshipId && 
                    (f.RequesterId == userId || f.ReceiverId == userId));

            if (friendship != null)
            {
                _context.Friendships.Remove(friendship);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Friend removed.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}