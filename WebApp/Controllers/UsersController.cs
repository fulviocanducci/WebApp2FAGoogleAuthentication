using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OtpNet;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly QRCodeOtpAuth _qRCodeOtpAuth;

        public UsersController(DatabaseContext context, QRCodeOtpAuth qRCodeOtpAuth)
        {
            _context = context;
            _qRCodeOtpAuth = qRCodeOtpAuth;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            User? user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Create()
        {
            byte[] key = KeyGeneration.GenerateRandomKey(20);
            string base32Secret = Base32Encoding.ToString(key);
            User user = new User
            {
                Id = 0,
                Name = "",
                Password = "",
                Secret = base32Secret
            };
            return View(user);
        }

        [HttpGet("[controller]/url/{id}")]
        public async Task<IActionResult> UrlAsync(int id)
        {
            User? user = await _context.Users.FindAsync(id);
            if (user == null) return RedirectToAction(nameof(Index));
            string issuer = "WebApp";
            string qrCodeImageAsBase64 = _qRCodeOtpAuth.RenderQrCodeImageBase64(user.Secret, issuer, user.Email);
            ViewBag.Secret = user.Secret;
            ViewBag.QRCodeImage = $"data:image/png;base64,{qrCodeImageAsBase64}";
            return View("UrlAsync");
        }

        [HttpPost]
        public IActionResult Verify(string secret, string code)
        {
            Totp totp = new Totp(Base32Encoding.ToBytes(secret));
            bool isValid = totp.VerifyTotp(code, out _, new VerificationWindow(0, 0));
            if (isValid)
            {
                ViewBag.Message = "2FA configurado com sucesso!";
            }
            else
            {
                ViewBag.Message = "Código inválido!";
            }
            return View("Verify");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Email,Name,Password,Secret")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Email,Name,Password,Secret")] User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
