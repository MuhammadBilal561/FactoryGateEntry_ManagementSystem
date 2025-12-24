using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Person
{
    internal class PersonModel
    {
        
        public int PersonId { get; set; }
        public string Name { get; set; }
        public string CNIC { get; set; }
        public string Contact { get; set; }
        public string PurposeOfVisit { get; set; }

        public PersonModel() { }
        public PersonModel(int personId, string name, string cNIC, string contact, string purposeOfVisit)
        {
            PersonId = personId;
            Name = name;
            CNIC = cNIC;
            Contact = contact;
            PurposeOfVisit = purposeOfVisit;
        }
    }

}
