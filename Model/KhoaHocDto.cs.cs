using System.ComponentModel.DataAnnotations;

namespace Model;

public record NguoiGoi(int Ma, string VaiTro);
public record KhoaHocThongTin(int Ma, int MaGiangVien, string TieuDe, string? DanhMuc, string? MoTa, bool DaCongBo);
public record TrangKhoaHoc(List<KhoaHocThongTin> DanhSach, int Tong);
public record BaiGiangThongTin(int Ma, string TieuDe, string? NoiDung, string? DuongDanVideo, int ThuTu);

public class KhoaHocYeuCau
{
    [Required, StringLength(200)] public string TieuDe { get; set; } = "";
    [StringLength(100)] public string? DanhMuc { get; set; }
    public string? MoTa { get; set; }
    public bool DaCongBo { get; set; }
}

public class BaiGiangYeuCau
{
    [Required, StringLength(200)] public string TieuDe { get; set; } = "";
    public string? NoiDung { get; set; }
    [Url, StringLength(500)] public string? DuongDanVideo { get; set; }
    public int ThuTu { get; set; }
}