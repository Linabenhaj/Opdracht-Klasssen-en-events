using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_oktober.NET
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }



        //Appointments toevoegen 
        public static List<Appointment> SeedingData
        {
            var list = new List<Appointment>
            {
                new Appointment
                {
                    Id = 1,
                    Title = "Meeting with Bob",
                    Description = "Discuss project updates",
                    Date = new DateTime(2023, 10, 5, 14, 0, 0),
                    Location = "Conference Room A"
                },
                new Appointment
                {
                    Id = 2,
                    Title = "Dentist Appointment",
                    Description = "Routine check-up",
                    Date = new DateTime(2023, 10, 10, 9, 30, 0),
                    Location = "Downtown Dental Clinic"
                },
                new Appointment
                {
                    Id = 3,
                    Title = "Lunch with Sarah",
                    Description = "Catch up over lunch",
                    Date = new DateTime(2023, 10, 12, 12, 0, 0),
                    Location = "Cafe Bistro"
                }
            };
        }
    }
}
