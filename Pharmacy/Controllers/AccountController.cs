
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.DAL.Context;
using Pharmacy.ViewModels;

namespace Pharmacy.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly PharmacyDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            PharmacyDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                UserName = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password."
                );

                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                await _signInManager.SignOutAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to load your account."
                );

                return View(model);
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (await _userManager.IsInRoleAsync(user, "Customer"))
                return RedirectToAction("Index", "Home");

            await _signInManager.SignOutAsync();

            ModelState.AddModelError(
                string.Empty,
                "Your account does not have an assigned role. Please contact the administrator."
            );

            return View(model);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyAccount()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction(nameof(Login));

            var nameParts = (user.FullName ?? string.Empty)
                .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.UserId == user.Id && a.IsDefault);

            var model = new MyAccountViewModel
            {
                FirstName = nameParts.Length > 0 ? nameParts[0] : string.Empty,
                LastName = nameParts.Length > 1 ? nameParts[1] : string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Street = address?.Street ?? string.Empty,
                City = address?.City ?? string.Empty,
                Area = address?.Area ?? string.Empty,
                Building = address?.Building ?? string.Empty,
                ApartmentNumber = address?.ApartmentNumber
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MyAccount(MyAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction(nameof(Login));

            var newEmail = model.Email.Trim();

            var existingUser = await _userManager.FindByEmailAsync(newEmail);

            if (existingUser != null && existingUser.Id != user.Id)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "This email address is already in use."
                );

                return View(model);
            }

            user.FullName = $"{model.FirstName.Trim()} {model.LastName.Trim()}";
            user.PhoneNumber = model.PhoneNumber;
            user.Email = newEmail;
            user.UserName = newEmail;
            user.NormalizedEmail = _userManager.NormalizeEmail(newEmail);
            user.NormalizedUserName = _userManager.NormalizeName(newEmail);
            user.EmailConfirmed = false;

            var userResult = await _userManager.UpdateAsync(user);

            if (!userResult.Succeeded)
            {
                foreach (var error in userResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.UserId == user.Id && a.IsDefault);

            if (address == null)
            {
                address = new Address
                {
                    UserId = user.Id,
                    IsDefault = true
                };

                _context.Addresses.Add(address);
            }

            address.Street = model.Street;
            address.City = model.City;
            address.Area = model.Area;
            address.Building = model.Building ?? string.Empty;
            address.ApartmentNumber = model.ApartmentNumber;

            await _context.SaveChangesAsync();
            await _signInManager.RefreshSignInAsync(user);

            TempData["AccountMessage"] =
                "Your account information has been updated successfully.";

            return RedirectToAction(nameof(MyAccount));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return Content("Access denied. You do not have permission to access this page.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}
