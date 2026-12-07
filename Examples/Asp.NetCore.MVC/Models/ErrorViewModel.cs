// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Asp.Net.Models
{
    public class ErrorViewModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
