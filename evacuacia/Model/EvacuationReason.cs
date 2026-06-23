using System.Collections.Generic;

namespace evacuacia
{
    public class EvacuationReason
    {
        public int Id { get; set; }
        public string ReasonName { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<EvacuationRequest> EvacuationRequests { get; set; } = new List<EvacuationRequest>();
    }
}