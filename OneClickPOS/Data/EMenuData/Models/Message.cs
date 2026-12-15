namespace OneClickPOS.Data.EMenuData.Models
{
    public class Response<T>
    {
        public string message { set; get; }
        public T data { set; get; }
    }
}
