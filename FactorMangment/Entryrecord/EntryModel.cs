using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorMangment.Entryrecord
{
    internal class EntryModel
    {
        public int EntryId { get; set; }
        public int? PersonId { get; set; }   // Nullable in case vehicle-only entry
        public int? VehicleId { get; set; }  // Nullable in case person-only entry
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public string EntryType { get; set; } // e.g., "Person", "Vehicle", "Both"

        public EntryModel() { }

        public EntryModel(int entryId, int? personId, int? vehicleId, DateTime entryTime, DateTime? exitTime, string entryType)
        {
            EntryId = entryId;
            PersonId = personId;
            VehicleId = vehicleId;
            EntryTime = entryTime;
            ExitTime = exitTime;
            EntryType = entryType;
        }
    }

}
