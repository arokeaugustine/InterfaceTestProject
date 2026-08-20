namespace InterfaceTestProject.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }
    }


    public class ResponseModel<T> : ResponseModel
    {
        public T Data { get; set; }
    }
}
