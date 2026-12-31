using BLL.Interfaces;
using DAL.Interfaces;
using Model;

namespace BLL;

public class KhoaHocBusiness : IKhoaHocBusiness
{
    private readonly IKhoaHocRepository _kho;
    public KhoaHocBusiness(IKhoaHocRepository kho) => _kho = kho;

    public TrangKhoaHoc TimKiem(string? tuKhoa, NguoiGoi nguoi, int trang, int kichThuoc) =>
        _kho.TimKiem(tuKhoa ?? "", nguoi, Math.Max(trang, 1), Math.Clamp(kichThuoc, 1, 100));
    public int Them(KhoaHocYeuCau k, NguoiGoi nguoi) => _kho.Them(k, nguoi);
    public bool Sua(int ma, KhoaHocYeuCau k, NguoiGoi nguoi) => _kho.Sua(ma, k, nguoi);
    public bool Xoa(int ma, NguoiGoi nguoi) => _kho.Xoa(ma, nguoi);
    public List<BaiGiangThongTin> DanhSachBaiGiang(int maKhoaHoc, NguoiGoi nguoi) => _kho.DanhSachBaiGiang(maKhoaHoc, nguoi);
    public bool ThemBaiGiang(int maKhoaHoc, BaiGiangYeuCau b, NguoiGoi nguoi) => _kho.ThemBaiGiang(maKhoaHoc, b, nguoi);
    public bool SuaBaiGiang(int ma, BaiGiangYeuCau b, NguoiGoi nguoi) => _kho.SuaBaiGiang(ma, b, nguoi);
    public bool XoaBaiGiang(int ma, NguoiGoi nguoi) => _kho.XoaBaiGiang(ma, nguoi);
}