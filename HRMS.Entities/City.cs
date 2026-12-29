using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Entities
{
    public class City
    {
        public int Id { get; set; }
        public string CityName { get; set; }
        public int State_Id { get; set; }
    }
}
