using System;
using System.Collections.Generic;

namespace TravelExperts.Repository.Domain
{
    public partial class TripTypes
    {
        public string TripTypeId { get; set; }
        public string Ttname { get; set; }

        public TripTypes()
        {
            Bookings = new HashSet<Bookings>();
        }

        public virtual ICollection<Bookings> Bookings { get; set; }
    }
}
