namespace IMS.Models
{
    [Serializable]
    public class JsonResponseViewModel
    {
        public int ResponseCode { get; set; }

        public string ResponseMessage { get; set; } = string.Empty;
        public string ProductList { get; set; } = string.Empty;
        public string SuppliertList { get; set; } = string.Empty;
    }
}
