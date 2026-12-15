using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class BoxInOutDTO
    {
        public bool Is_In { get; set; }
        public string Side { get; set; }
        public decimal Value { get; set; }
        public DateTime Date { get; set; }

        public List<SafesDTO> safes { get; set; }
    }
}
