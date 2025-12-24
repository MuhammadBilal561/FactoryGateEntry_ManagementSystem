using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Person
{
    internal class PersonService
    {
        private readonly Person_repo _repo = new Person_repo();

        public bool AddPerson(PersonModel p) => _repo.AddPerson(p);
        public DataTable GetAllPersons() => _repo.GetAllPersons();
        //public bool DeletePerson(int id) => _repo.DeletePerson(id);

        public bool DeletePerson(int id)
        {
            return _repo.DeletePerson(id);
        }


    }
}
