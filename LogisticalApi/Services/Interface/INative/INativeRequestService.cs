namespace LogisticalApi.Services.Interface
{
    public interface INativeRequestService
    {
        HttpResponseMessage Post(Stream content);
        HttpResponseMessage Request(HttpMethod method, Stream content);
        string GenerateNativeStaffRequest(string Username);
        string GenerateNativeVesselRequest(string Username);
    }
}
