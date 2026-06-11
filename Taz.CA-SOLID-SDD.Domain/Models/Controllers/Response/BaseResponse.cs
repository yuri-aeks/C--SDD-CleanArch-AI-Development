namespace Taz.CA_SOLID_SDD.Domain.Models.Controllers.Response
{
    public class BaseResponse<T>
    {
        public IList<string>? Errors { get; set; }
        public T? Data { get; set; }
        public IList<string>? CustomData { get; set; }
    }
}
