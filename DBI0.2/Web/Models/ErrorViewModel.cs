namespace Web.Models;

public class ErrorViewModel
{
    public required string Message { get; set; }
    public int StatusCode { get; set; }
    public bool ShowRequestId { get; set; }
    public required object RequestId { get; set; }
}