using BloodBankManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodBankManagement.Controllers
{
    public class DonorController : Controller
    {
        private readonly BloodBankDBContext db;

        public DonorController(BloodBankDBContext context)
        {
            db = context;
        }

        // READ: Show all donors
        public IActionResult Index()
        {
            var donors = db.Donors.ToList();
            return View(donors);
        }

        // CREATE: Show form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Save donor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Donor donor)
        {
            ValidateDonor(donor);

            if (!ModelState.IsValid)
            {
                return View(donor);
            }

            db.Donors.Add(donor);
            db.SaveChanges();

            TempData["Message"] = "Donor created successfully.";
            return RedirectToAction("Index");
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var donor = db.Donors
                .Include(d => d.Donations)
                .FirstOrDefault(d => d.DonorId == id);

            if (donor == null)
            {
                return NotFound();
            }

            return View(donor);
        }

        // EDIT: Show form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var donor = db.Donors.Find(id);

            if (donor == null)
            {
                return NotFound();
            }

            return View(donor);
        }

        // EDIT: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Donor donor)
        {
            ValidateDonor(donor);

            if (!ModelState.IsValid)
            {
                return View(donor);
            }

            var existingDonor = db.Donors.Find(donor.DonorId);

            if (existingDonor == null)
            {
                return NotFound();
            }

            existingDonor.FullName = donor.FullName;
            existingDonor.BloodGroup = donor.BloodGroup;
            existingDonor.ContactNo = donor.ContactNo;
            existingDonor.City = donor.City;
            existingDonor.LastDonationDate = donor.LastDonationDate;

            db.SaveChanges();

            TempData["Message"] = "Donor updated successfully.";
            return RedirectToAction("Index");
        }

        // DELETE: Show confirmation
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var donor = db.Donors.Find(id);

            if (donor == null)
            {
                return NotFound();
            }

            return View(donor);
        }

        // DELETE: Confirm deletion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int donorId)
        {
            var donor = db.Donors.Find(donorId);

            if (donor == null)
            {
                return NotFound();
            }

            db.Donors.Remove(donor);
            db.SaveChanges();

            TempData["Message"] = "Donor deleted successfully.";
            return RedirectToAction("Index");
        }




        // LINQ 1: Filter donors by selected blood group
        [HttpGet]
        public IActionResult FilterByBloodGroup(string bloodGroup)
        {
            var query = db.Donors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(bloodGroup))
            {
                query = query.Where(d => d.BloodGroup == bloodGroup);
            }

            ViewBag.SelectedBloodGroup = bloodGroup;

            var donors = query
                .OrderBy(d => d.FullName)
                .ToList();

            return View(donors);
        }


        // LINQ 2: Sort donors by LastDonationDate, recent first
        public IActionResult SortByLastDonation()
        {
            var donors = db.Donors
                .OrderByDescending(d => d.LastDonationDate)
                .ToList();

            return View(donors);
        }


        // LINQ 3: Show each donor with total donation count
        public IActionResult DonationCount()
        {
            var donorDonationCounts = db.Donors
                .Select(d => new DonorDonationCountViewModel
                {
                    DonorId = d.DonorId,
                    FullName = d.FullName,
                    BloodGroup = d.BloodGroup,
                    TotalDonations = d.Donations.Count()
                })
                .OrderByDescending(d => d.TotalDonations)
                .ThenBy(d => d.FullName)
                .ToList();

            return View(donorDonationCounts);
        }


        // LINQ 4: Calculate total blood volume collected
        public IActionResult TotalVolume()
        {
            int totalVolume = db.Donations
                .Sum(d => (int?)d.VolumeMl) ?? 0;

            ViewBag.TotalVolume = totalVolume;

            return View();
        }
       
        private void ValidateDonor(Donor donor)
        {
            if (string.IsNullOrWhiteSpace(donor.FullName))
            {
                ModelState.AddModelError(
                    "FullName",
                    "Full name is required."
                );
            }
            else if (donor.FullName.Trim().Length < 3)
            {
                ModelState.AddModelError(
                    "FullName",
                    "Full name must contain at least 3 characters."
                );
            }

            string[] validBloodGroups =
            {
                "A+", "A-",
                "B+", "B-",
                "AB+", "AB-",
                "O+", "O-"
            };

            if (string.IsNullOrWhiteSpace(donor.BloodGroup))
            {
                ModelState.AddModelError(
                    "BloodGroup",
                    "Blood group is required."
                );
            }
            else if (!validBloodGroups.Contains(
                donor.BloodGroup.ToUpper()))
            {
                ModelState.AddModelError(
                    "BloodGroup",
                    "Please select a valid blood group."
                );
            }

            if (string.IsNullOrWhiteSpace(donor.ContactNo))
            {
                ModelState.AddModelError(
                    "ContactNo",
                    "Contact number is required."
                );
            }
            else if (!donor.ContactNo.All(char.IsDigit))
            {
                ModelState.AddModelError(
                    "ContactNo",
                    "Contact number must contain digits only."
                );
            }
            else if (donor.ContactNo.Length < 11 ||
                     donor.ContactNo.Length > 20)
            {
                ModelState.AddModelError(
                    "ContactNo",
                    "Contact number must contain between 11 and 20 digits."
                );
            }

            if (string.IsNullOrWhiteSpace(donor.City))
            {
                ModelState.AddModelError(
                    "City",
                    "City is required."
                );
            }

            if (donor.LastDonationDate.HasValue &&
                donor.LastDonationDate.Value >
                DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(
                    "LastDonationDate",
                    "Last donation date cannot be in the future."
                );
            }
        }
    }
}