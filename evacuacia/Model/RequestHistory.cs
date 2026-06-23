using System;

namespace evacuacia
{
    public class RequestHistory
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int? OldStatusId { get; set; }
        public int NewStatusId { get; set; }
        public DateTime ChangeDatetime { get; set; }
        public int? ChangedByUserId { get; set; }
        public string? Notes { get; set; }

        public virtual EvacuationRequest EvacuationRequest { get; set; }
        public virtual RequestStatus? OldStatus { get; set; }
        public virtual RequestStatus NewStatus { get; set; }
        public virtual User? ChangedByUser { get; set; }
    }
}