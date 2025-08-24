using CargowiseLibrary.NativeStaff;
using System.Text.Json.Serialization;

namespace LogisticalApi.Dtos.CargowiseData
{
    public class CargowiseNativeStaffDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        [JsonIgnore]
        public string Password { get; set; }
        public object LastLogin { get; set; }
        public string BranchActive { get; set; }
        public string Role { get; set; }
    }
}
