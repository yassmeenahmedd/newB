namespace mango.web.Models
{
    public class ResponceDTO
    {
        public object? Result { get; set; }
        public bool isSuccess {  get; set; } =true;
        public string errmsg { get; set; }
    }
}
