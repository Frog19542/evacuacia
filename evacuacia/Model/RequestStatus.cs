using System.Collections.Generic;

namespace evacuacia
{
    public class RequestStatus
    {
        public int Id { get; set; }
        public string StatusName { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<EvacuationRequest> EvacuationRequests { get; set; } = new List<EvacuationRequest>();
        public virtual ICollection<RequestHistory> RequestHistoriesAsOld { get; set; } = new List<RequestHistory>();
        public virtual ICollection<RequestHistory> RequestHistoriesAsNew { get; set; } = new List<RequestHistory>();


        public string StatusColor
        {
            get
            {
                return StatusName switch
                {
                    "Принята" => "#3498DB",
                    "Назначена" => "#F39C12",
                    "В пути к клиенту" => "#E67E22",
                    "Выполняется погрузка" => "#9B59B6",
                    "В пути к месту доставки" => "#1ABC9C",
                    "Завершена" => "#27AE60",
                    "Отменена" => "#E74C3C",
                    _ => "#95A5A6"
                };
            }
        }
    }
}