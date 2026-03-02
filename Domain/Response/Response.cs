using System.Net;

namespace Domain.Response;

public class Response<T>
{
    public T? Data { get; set; }
    public string? Massage { get; set; }
    public int StatusCode { get; set; }

    public Response(T data)
    {
        Data = data;
        Massage = "Success";
        StatusCode = 200;
    }

    public Response(HttpStatusCode statusCode, string massage)
    {
        Data = default;
        Massage = massage;
        StatusCode = (int)statusCode;
    }
}