using Newtonsoft.Json;

namespace HRMS.Business.DTOs.Datatable
{
    public class DataTableRequest
    {
        [JsonProperty]
        public int Draw { get; set; }
        [JsonProperty]
        public int Start { get; set; }

        [JsonProperty]

        public int Length { get; set; } = 10;

        [JsonProperty]
        public DataTableSearch Search { get; set; } = new();

        [JsonProperty]
        public List<DataTableOrder> Order { get; set; } = new();
    }

    public class DataTableSearch
    {
        [JsonProperty]
        public string Value { get; set; } = string.Empty;
    }

    public class DataTableOrder
    {
        [JsonProperty]
        public int Column { get; set; }

        [JsonProperty]
        public string Dir { get; set; } = "asc";
    }

    public class DataTableResponse<T>
    {
        public int Draw { get; set; }

        public int RecordsTotal { get; set; }

        public int RecordsFiltered { get; set; }

        public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    }
}
