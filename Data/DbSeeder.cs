using VeterinaryClinic.Models;

namespace VeterinaryClinic.Data
{
    public static class DbSeeder
    {
        public static void Initialize(ClinicDbContext context)
        {
            context.Database.EnsureCreated();

            // Check if database already has data
            if (context.VetDoctors.Any())
            {
                return; // DB has been seeded
            }

            // Seed VetDoctors
            var vetDoctors = new VetDoctor[]
            {
                new VetDoctor { Name = "Dr. Sarah Johnson", Specialty = "Surgery" },
                new VetDoctor { Name = "Dr. Michael Chen", Specialty = "Dermatology" },
                new VetDoctor { Name = "Dr. Emily Wilson", Specialty = "Internal Medicine" }
            };

            context.VetDoctors.AddRange(vetDoctors);
            context.SaveChanges();

            // Seed Pets
            var pets = new Pet[]
            {
                new Pet { MicrochipId = "M001", Name = "Buddy", Species = "Dog", VetDoctorId = 1 },
                new Pet { MicrochipId = "M002", Name = "Whiskers", Species = "Cat", VetDoctorId = 2 },
                new Pet { MicrochipId = "M003", Name = "Max", Species = "Dog", VetDoctorId = 1 },
                new Pet { MicrochipId = "M004", Name = "Luna", Species = "Cat", VetDoctorId = 3 }
            };

            context.Pets.AddRange(pets);
            context.SaveChanges();

            // Seed PetProfiles
            var petProfiles = new PetProfile[]
            {
                new PetProfile { PetId = 1, VetNotes = "Healthy adult dog. Requires annual vaccination. Good temperament." },
                new PetProfile { PetId = 2, VetNotes = "Senior cat with mild arthritis. Prescribed joint supplements." },
                new PetProfile { PetId = 3, VetNotes = "Young energetic dog. Needs regular exercise and training." },
                new PetProfile { PetId = 4, VetNotes = "Indoor cat. Up to date on all vaccinations. Healthy weight." }
            };

            context.PetProfiles.AddRange(petProfiles);
            context.SaveChanges();
        }
    }
}