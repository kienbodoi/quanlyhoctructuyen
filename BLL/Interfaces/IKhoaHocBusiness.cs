using Model;

namespace BLL.Interfaces;

public interface IKhoaHocBusiness
{
    TrangKhoaHoc TimKiem(string? tuKhoa, NguoiGoi nguoi, int trang, int kichThuoc);
    int Them(KhoaHocYeuCau k, NguoiGoi nguoi);
    bool Sua(int ma, KhoaHocYeuCau k, NguoiGoi nguoi);
    bool Xoa(int ma, NguoiGoi nguoi);
    List<BaiGiangThongTin> DanhSachBaiGiang(int maKhoaHoc, NguoiGoi nguoi);
    bool ThemBaiGiang(int maKhoaHoc, BaiGiangYeuCau b, NguoiGoi nguoi);
    bool SuaBaiGiang(int ma, BaiGiangYeuCau b, NguoiGoi nguoi);
    bool XoaBaiGiang(int ma, NguoiGoi nguoi);
}