using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.Website.UtillityLibrary
{
    public class DomainAgeCalculator
    {
        public domainAge calculateAge(DateTime registrationDate)
        {
            DateTime Today = DateTime.Now;
            TimeSpan ts = Today - registrationDate;
            DateTime Age = DateTime.MinValue + ts;
            domainAge _domainAge = new domainAge();
            _domainAge.years = Age.Year - 1; _domainAge.months = Age.Month - 1; _domainAge.days = Age.Day - 1;
            return _domainAge;
        }
    }

    public class domainAge
    {
        public int years { get; set; }
        public int months { get; set; }
        public int days { get; set; }
    }
}