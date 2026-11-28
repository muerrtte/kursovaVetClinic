using System;
using VetClinic.Models;

namespace VetClinic.Data
{
    /// <summary>Demo data created on the first start of the application.</summary>
    public static class SeedData
    {
        public static ClinicData Create()
        {
            var data = new ClinicData();
            DateTime today = DateTime.Today;

            data.Clients.Add(new Client { Id = 1, FullName = "Коваленко Ірина Петрівна", Phone = "+380671234567", Address = "м. Київ, вул. Січових Стрільців, 12, кв. 5", Email = "kovalenko@example.com" });
            data.Clients.Add(new Client { Id = 2, FullName = "Мельник Олег Васильович", Phone = "+380502223344", Address = "м. Київ, просп. Перемоги, 45" });
            data.Clients.Add(new Client { Id = 3, FullName = "Шевчук Марія Андріївна", Phone = "+380933334455", Address = "м. Бровари, вул. Київська, 7", Email = "shevchuk.m@example.com" });

            data.Pets.Add(new Pet { Id = 1, Name = "Барсик", Species = Species.Cat, Breed = "Британська короткошерста", Sex = Sex.Male, BirthDate = today.AddYears(-3).AddMonths(-2), Weight = 5.4, ClientId = 1, Notes = "Алергія на курку" });
            data.Pets.Add(new Pet { Id = 2, Name = "Рекс", Species = Species.Dog, Breed = "Німецька вівчарка", Sex = Sex.Male, BirthDate = today.AddYears(-5), Weight = 34, ClientId = 2 });
            data.Pets.Add(new Pet { Id = 3, Name = "Луна", Species = Species.Dog, Breed = "Джек-рассел-тер'єр", Sex = Sex.Female, BirthDate = today.AddMonths(-8), Weight = 6.1, ClientId = 3 });
            data.Pets.Add(new Pet { Id = 4, Name = "Кеша", Species = Species.Bird, Breed = "Хвилястий папуга", Sex = Sex.Male, BirthDate = today.AddYears(-1).AddMonths(-4), Weight = 0.04, ClientId = 1 });

            data.Visits.Add(new Visit { Id = 1, PetId = 1, Date = today.AddDays(-20).AddHours(10), Doctor = "Петренко А. В.", Complaint = "Поганий апетит", Diagnosis = "Гастрит", Treatment = "Дієта, омепразол 5 днів", Cost = 650, IsPaid = true });
            data.Visits.Add(new Visit { Id = 2, PetId = 2, Date = today.AddDays(-7).AddHours(14.5), Doctor = "Іваненко О. С.", Complaint = "Кульгає на ліву лапу", Diagnosis = "Розтягнення зв'язок", Treatment = "Обмеження навантаження, мелоксикам", Cost = 900, IsPaid = true });
            data.Visits.Add(new Visit { Id = 3, PetId = 3, Date = today.AddDays(-2).AddHours(11), Doctor = "Петренко А. В.", Complaint = "Планова вакцинація", Diagnosis = "Здорова", Treatment = "Вакцина DHPPi+L", Cost = 750, IsPaid = false });
            data.Visits.Add(new Visit { Id = 4, PetId = 4, Date = today.AddHours(12), Doctor = "Іваненко О. С.", Complaint = "Скубе пір'я", Cost = 400 });
            data.Visits.Add(new Visit { Id = 5, PetId = 1, Date = today.AddHours(16), Doctor = "Петренко А. В.", Complaint = "Повторний огляд", Cost = 300 });

            return data;
        }
    }
}
