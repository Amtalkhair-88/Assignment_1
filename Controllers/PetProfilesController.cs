using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;
using VeterinaryClinic.Models;

namespace VeterinaryClinic.Controllers
{
    public class PetProfilesController : Controller
    {
        private readonly ClinicDbContext _context;

        public PetProfilesController(ClinicDbContext context)
        {
            _context = context;
        }

        // GET: PetProfiles
        public async Task<IActionResult> Index()
        {
            var petProfiles = await _context.PetProfiles
                .Include(pp => pp.Pet)
                .ToListAsync();
            return View(petProfiles);
        }

        // GET: PetProfiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var petProfile = await _context.PetProfiles
                .Include(pp => pp.Pet)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (petProfile == null)
            {
                return NotFound();
            }

            return View(petProfile);
        }

        // GET: PetProfiles/Create
        public IActionResult Create()
        {
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name");
            return View();
        }

        // POST: PetProfiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PetId,VetNotes")] PetProfile petProfile)
        {
            if (ModelState.IsValid)
            {
                _context.Add(petProfile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petProfile.PetId);
            return View(petProfile);
        }

        // GET: PetProfiles/Upload
        public IActionResult Upload()
        {
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name");
            return View();
        }

        // POST: PetProfiles/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(int petId, IFormFile vetNotesFile)
        {
            if (vetNotesFile == null || vetNotesFile.Length == 0)
            {
                ModelState.AddModelError("vetNotesFile", "Please select a file.");
                ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petId);
                return View();
            }

            // Check if file is text file
            var allowedExtensions = new[] { ".txt" };
            var fileExtension = Path.GetExtension(vetNotesFile.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("vetNotesFile", "Only .txt files are allowed.");
                ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petId);
                return View();
            }

            try
            {
                // Read the file content
                using var reader = new StreamReader(vetNotesFile.OpenReadStream());
                var vetNotes = await reader.ReadToEndAsync();

                // Check if pet profile already exists
                var existingProfile = await _context.PetProfiles
                    .FirstOrDefaultAsync(pp => pp.PetId == petId);

                if (existingProfile != null)
                {
                    // Update existing profile
                    existingProfile.VetNotes = vetNotes;
                    _context.Update(existingProfile);
                }
                else
                {
                    // Create new profile
                    var petProfile = new PetProfile
                    {
                        PetId = petId,
                        VetNotes = vetNotes
                    };
                    _context.Add(petProfile);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error processing file: {ex.Message}");
                ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petId);
                return View();
            }
        }

        // GET: PetProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var petProfile = await _context.PetProfiles.FindAsync(id);
            if (petProfile == null)
            {
                return NotFound();
            }
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petProfile.PetId);
            return View(petProfile);
        }

        // POST: PetProfiles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PetId,VetNotes")] PetProfile petProfile)
        {
            if (id != petProfile.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(petProfile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PetProfileExists(petProfile.Id))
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
            ViewData["PetId"] = new SelectList(_context.Pets, "Id", "Name", petProfile.PetId);
            return View(petProfile);
        }

        // GET: PetProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var petProfile = await _context.PetProfiles
                .Include(pp => pp.Pet)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (petProfile == null)
            {
                return NotFound();
            }

            return View(petProfile);
        }

        // POST: PetProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var petProfile = await _context.PetProfiles.FindAsync(id);
            if (petProfile != null)
            {
                _context.PetProfiles.Remove(petProfile);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PetProfileExists(int id)
        {
            return _context.PetProfiles.Any(e => e.Id == id);
        }
    }
}