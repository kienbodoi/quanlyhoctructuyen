using System.Security.Claims;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace quanlyhoctructuyen.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class KhoaHocController : ControllerBase
{
    private const string NguoiSoan = "GiangVien,QuanTri";
    private readonly IKhoaHocBusiness _khoaHoc;
    public KhoaHocController(IKhoaHocBusiness khoaHoc) => _khoaHoc = khoaHoc;

    private NguoiGoi Toi => new(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                                User.FindFirstValue(ClaimTypes.Role)!);
    private IActionResult KetQua(bool ok) => ok ? NoContent() : NotFound();

    [HttpGet("khoa-hoc")]
    public IActionResult TimKiem(string? tuKhoa, int trang = 1, int kichThuoc = 10) =>
        Ok(_khoaHoc.TimKiem(tuKhoa, Toi, trang, kichThuoc));

    [HttpPost("khoa-hoc"), Authorize(Roles = NguoiSoan)]
    public IActionResult Them(KhoaHocYeuCau k) => Ok(new { ma = _khoaHoc.Them(k, Toi) });

    [HttpPut("khoa-hoc/{ma}"), Authorize(Roles = NguoiSoan)]
    public IActionResult Sua(int ma, KhoaHocYeuCau k) => KetQua(_khoaHoc.Sua(ma, k, Toi));

    [HttpDelete("khoa-hoc/{ma}"), Authorize(Roles = NguoiSoan)]
    public IActionResult Xoa(int ma) => KetQua(_khoaHoc.Xoa(ma, Toi));

    [HttpGet("khoa-hoc/{maKhoaHoc}/bai-giang"), Authorize(Roles = NguoiSoan)]
    public IActionResult DanhSachBaiGiang(int maKhoaHoc) => Ok(_khoaHoc.DanhSachBaiGiang(maKhoaHoc, Toi));

    [HttpPost("khoa-hoc/{maKhoaHoc}/bai-giang"), Authorize(Roles = NguoiSoan)]
    public IActionResult ThemBaiGiang(int maKhoaHoc, BaiGiangYeuCau b) =>
        KetQua(_khoaHoc.ThemBaiGiang(maKhoaHoc, b, Toi));

    [HttpPut("bai-giang/{ma}"), Authorize(Roles = NguoiSoan)]
    public IActionResult SuaBaiGiang(int ma, BaiGiangYeuCau b) => KetQua(_khoaHoc.SuaBaiGiang(ma, b, Toi));

    [HttpDelete("bai-giang/{ma}"), Authorize(Roles = NguoiSoan)]
    public IActionResult XoaBaiGiang(int ma) => KetQua(_khoaHoc.XoaBaiGiang(ma, Toi));
}