using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class AddtionDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public List<string> AddtionIds { get; set; } = new List<string>();

    }
}
