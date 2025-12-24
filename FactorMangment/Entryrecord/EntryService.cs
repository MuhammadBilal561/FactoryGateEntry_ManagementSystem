using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Entryrecord
{
    internal class EntryService
    {
        private readonly Entry_repo _repo = new Entry_repo();

        // Add a new entry
        public bool AddEntry(EntryModel entry)
        {
            if (entry.PersonId == null && entry.VehicleId == null)
                throw new Exception("Entry must have at least a Person or Vehicle.");
            entry.EntryTime = DateTime.Now;
            return _repo.AddEntry(entry);
        }

        // Mark exit for an entry
        public bool MarkExit(EntryModel e)
        {
            return _repo.MarkExit(e);
        }

        // Get all entries
        public DataTable GetAllEntries()
        {
            return _repo.GetAllEntries();
        }
    }
}
