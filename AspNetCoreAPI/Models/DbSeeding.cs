/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using Microsoft.EntityFrameworkCore;

namespace AspNetCoreAPI.Models;

public class DbSeeding(ModelBuilder mb)
{
    public void Seed()
    {
        this.CreatePersons();
        this.CreatePhones();
    }

    private void CreatePersons()
    {
        var persons = new[]
        {
            new Person { PersonId = 1001, Name = "Alessio", Surname = "Saltarin", Age = 47, SerialNumber = "1" },
            new Person { PersonId = 1002, Name = "Elena", Surname = "Zambrelli", Age = 27, SerialNumber = "2" },
            new Person { PersonId = 1003, Name = "Giovanni", Surname = "Rossi", Age = 43, SerialNumber = "3" },
            new Person { PersonId = 1004, Name = "Mauro", Surname = "Sangiovanni", Age = 21, SerialNumber = "4" },
            new Person { PersonId = 1005, Name = "Chiara", Surname = "Bianchi", Age = 35, SerialNumber = "5" },
            new Person { PersonId = 1006, Name = "Luca", Surname = "Verdi", Age = 52, SerialNumber = "6" },
            new Person { PersonId = 1007, Name = "Sara", Surname = "Neri", Age = 29, SerialNumber = "7" },
            new Person { PersonId = 1008, Name = "Marco", Surname = "Ferrari", Age = 38, SerialNumber = "8" },
            new Person { PersonId = 1009, Name = "Giulia", Surname = "Romano", Age = 24, SerialNumber = "9" },
            new Person { PersonId = 1010, Name = "Paolo", Surname = "Colombo", Age = 61, SerialNumber = "10" },
            new Person { PersonId = 1011, Name = "Francesca", Surname = "Ricci", Age = 33, SerialNumber = "11" },
            new Person { PersonId = 1012, Name = "Davide", Surname = "Marino", Age = 45, SerialNumber = "12" },
            new Person { PersonId = 1013, Name = "Laura", Surname = "Greco", Age = 31, SerialNumber = "13" },
            new Person { PersonId = 1014, Name = "Stefano", Surname = "Bruno", Age = 57, SerialNumber = "14" },
            new Person { PersonId = 1015, Name = "Anna", Surname = "Gallo", Age = 26, SerialNumber = "15" }
        };
        mb.Entity<Person>().HasData(persons);
    }

    private void CreatePhones()
    {
        var phones = new[]
        {
            new Phone { PhoneId = 1, PersonId = 1001, Prefix = "+39", Number = "3300000000" },
            new Phone { PhoneId = 2, PersonId = 1001, Prefix = "+44", Number = "3307654321" },
            new Phone { PhoneId = 3, PersonId = 1002, Prefix = "+44", Number = "3301111111" },
            new Phone { PhoneId = 4, PersonId = 1002, Prefix = "+1", Number = "3308765432" },
            new Phone { PhoneId = 5, PersonId = 1003, Prefix = "+1", Number = "3302222222" },
            new Phone { PhoneId = 6, PersonId = 1003, Prefix = "+33", Number = "3309876543" },
            new Phone { PhoneId = 7, PersonId = 1004, Prefix = "+33", Number = "3303333333" },
            new Phone { PhoneId = 8, PersonId = 1004, Prefix = "+49", Number = "3310987654" },
            new Phone { PhoneId = 9, PersonId = 1005, Prefix = "+49", Number = "3304444444" },
            new Phone { PhoneId = 10, PersonId = 1005, Prefix = "+39", Number = "3312098765" },
            new Phone { PhoneId = 11, PersonId = 1006, Prefix = "+39", Number = "3305555555" },
            new Phone { PhoneId = 12, PersonId = 1006, Prefix = "+44", Number = "3313209876" },
            new Phone { PhoneId = 13, PersonId = 1007, Prefix = "+44", Number = "3306666666" },
            new Phone { PhoneId = 14, PersonId = 1007, Prefix = "+1", Number = "3314320987" },
            new Phone { PhoneId = 15, PersonId = 1008, Prefix = "+1", Number = "3307777777" },
            new Phone { PhoneId = 16, PersonId = 1008, Prefix = "+33", Number = "3315432098" },
            new Phone { PhoneId = 17, PersonId = 1009, Prefix = "+33", Number = "3308888888" },
            new Phone { PhoneId = 18, PersonId = 1009, Prefix = "+49", Number = "3316543209" },
            new Phone { PhoneId = 19, PersonId = 1010, Prefix = "+49", Number = "3309999999" },
            new Phone { PhoneId = 20, PersonId = 1010, Prefix = "+39", Number = "3317654320" },
            new Phone { PhoneId = 21, PersonId = 1011, Prefix = "+39", Number = "3311111110" },
            new Phone { PhoneId = 22, PersonId = 1011, Prefix = "+44", Number = "3318765431" },
            new Phone { PhoneId = 23, PersonId = 1012, Prefix = "+44", Number = "3312222221" },
            new Phone { PhoneId = 24, PersonId = 1012, Prefix = "+1", Number = "3319876542" },
            new Phone { PhoneId = 25, PersonId = 1013, Prefix = "+1", Number = "3313333332" },
            new Phone { PhoneId = 26, PersonId = 1013, Prefix = "+33", Number = "3320987653" },
            new Phone { PhoneId = 27, PersonId = 1014, Prefix = "+33", Number = "3314444443" },
            new Phone { PhoneId = 28, PersonId = 1014, Prefix = "+49", Number = "3322098764" },
            new Phone { PhoneId = 29, PersonId = 1015, Prefix = "+49", Number = "3315555554" },
            new Phone { PhoneId = 30, PersonId = 1015, Prefix = "+39", Number = "3323209875" }
        };
        mb.Entity<Phone>().HasData(phones);
    }
}
