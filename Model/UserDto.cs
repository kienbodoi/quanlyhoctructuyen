using System.ComponentModel.DataAnnotations;

namespace Model;

public record UserItem(int Id, string FullName, string Email, string Role, bool IsLocked);
public record PagedResult(List<UserItem> Items, int Total);

public class SetRoleRequest
{
    [Required, RegularExpression("QuanTri|GiangVien|SinhVien")]
    public string Role { get; set; } = "";
}
public class SetLockRequest { public bool IsLocked { get; set; } }