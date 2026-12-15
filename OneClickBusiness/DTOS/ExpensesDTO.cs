using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ExpenceDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public DateTime Date_Time { get; set; }
        public string Session_Id { get; set; }
        public int No { get; set; }
        public string Casher_Id { get; set; }
        public int BranchId { get; set; }
        public string SideId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedUserId { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastActionUserId { get; set; }

        public List<SafesDTO> safes { get; set; }
    }

    public class ExpenceSideDTO
    {
        public string Id { get; set; }
        public string SideName { get; set; }
        public string UserId { get; set; }
        public DateTime? Date { get; set; } 
    }


}
