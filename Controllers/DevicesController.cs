using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DeviceHubLite.Data;
using DeviceHubLite.Models;

namespace DeviceHubLite.Controllers
{
    [Authorize]
    public class DevicesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const int PageSize = 10;
        public DevicesController(ApplicationDbContext db) => _db = db;

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? q, int? brandId, int? providerId, int page = 1)
        {
            if (page < 1) page = 1;
            var query = _db.Devices.Include(d => d.Brand).Include(d => d.InsuranceProvider).AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(d => d.ModelName.ToLower().Contains(q.ToLower()) || d.Imei.Contains(q));
            if (brandId.HasValue) query = query.Where(d => d.BrandId == brandId);
            if (providerId.HasValue) query = query.Where(d => d.InsuranceProviderId == providerId);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(d => d.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            await PopulateSelections(brandId, providerId);
            ViewBag.Query = q; ViewBag.BrandId = brandId; ViewBag.ProviderId = providerId;
            ViewBag.Page = page; ViewBag.TotalPages = (int)Math.Ceiling(total / (double)PageSize); ViewBag.TotalItems = total;
            return View(items);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var device = await _db.Devices.Include(d => d.Brand).Include(d => d.InsuranceProvider).FirstOrDefaultAsync(d => d.Id == id);
            return device == null ? NotFound() : View(device);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await PopulateSelections();
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Device device)
        {
            if (!await ValidateForeignKeys(device)) ModelState.AddModelError("", "Invalid Brand or Insurance Provider.");
            if (!ModelState.IsValid) { await PopulateSelections(device.BrandId, device.InsuranceProviderId); return View(device); }
            _db.Devices.Add(device); await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var device = await _db.Devices.FindAsync(id); if (device == null) return NotFound();
            await PopulateSelections(device.BrandId, device.InsuranceProviderId); return View(device);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Device device)
        {
            if (id != device.Id) return BadRequest();
            if (!await ValidateForeignKeys(device)) ModelState.AddModelError("", "Invalid Brand or Insurance Provider.");
            if (!ModelState.IsValid) { await PopulateSelections(device.BrandId, device.InsuranceProviderId); return View(device); }
            _db.Entry(device).State = EntityState.Modified; await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var device = await _db.Devices.Include(d => d.Brand).Include(d => d.InsuranceProvider).FirstOrDefaultAsync(d => d.Id == id);
            return device == null ? NotFound() : View(device);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var device = await _db.Devices.FindAsync(id);
            if (device != null) { _db.Devices.Remove(device); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateSelections(int? brandId = null, int? providerId = null)
        {
            var brands = await _db.Brands.OrderBy(b => b.Name).ToListAsync();
            var providers = await _db.InsuranceProviders.OrderBy(p => p.Name).ToListAsync();
            ViewBag.Brands = new SelectList(brands, "Id", "Name", brandId);
            ViewBag.Providers = new SelectList(providers, "Id", "Name", providerId);
        }

        private async Task<bool> ValidateForeignKeys(Device d) =>
            await _db.Brands.AnyAsync(b => b.Id == d.BrandId) && await _db.InsuranceProviders.AnyAsync(p => p.Id == d.InsuranceProviderId);
    }
}
