using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace evacuacia
{
    public class EvacuationRequest
    {
        public int Id { get; set; }
        public string RequestNumber { get; set; }
        public DateTime CreatedDatetime { get; set; }
        public string PickupAddress { get; set; }
        public string DeliveryAddress { get; set; }
        public decimal? DistanceKm { get; set; }
        public string Priority { get; set; }
        public string? Notes { get; set; }
        public int ClientId { get; set; }
        public int VehicleId { get; set; }
        public int ReasonId { get; set; }
        public int StatusId { get; set; }
        public int? TowTruckId { get; set; }
        public int? StorageLocationId { get; set; }

        
        public virtual Client Client { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual EvacuationReason EvacuationReason { get; set; }
        public virtual RequestStatus RequestStatus { get; set; }
        public virtual TowTruck? TowTruck { get; set; }
        public virtual StorageLocation? StorageLocation { get; set; }
        public virtual Order? Order { get; set; }
        public virtual ICollection<RequestHistory> RequestHistories { get; set; } = new List<RequestHistory>();

        [NotMapped]
        public string PriorityColor
        {
            get
            {
                return Priority switch
                {
                    "LOW" => "#27AE60",
                    "MEDIUM" => "#F39C12",
                    "HIGH" => "#E67E22",
                    "URGENT" => "#E74C3C",
                    _ => "#95A5A6"
                };
            }
        }

        [NotMapped]
        public string StatusColor => RequestStatus?.StatusColor ?? "#95A5A6";
    }
}