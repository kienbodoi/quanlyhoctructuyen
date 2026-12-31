using System.Data;
using DAL.Helper;
using DAL.Interfaces;
using Model;

namespace DAL;

public class KhoaHocRepository : IKhoaHocRepository
{
    private readonly IDatabaseHelper _db;
    public KhoaHocRepository(IDatabaseHelper db) => _db = db;

    private static object GiaTri(string? s) => (object?)s ?? DBNull.Value;
    private bool CoThayDoi(string thuTuc, params (string, object)[] thamSo) =>
        (int)_db.Query(thuTuc, thamSo).Rows[0]["SoDong"] > 0;

    public TrangKhoaHoc TimKiem(string tuKhoa, NguoiGoi nguoi, int trang, int kichThuoc)
    {
        var bang = _db.Query("sp_KhoaHoc_TimKiem", ("@TuKhoa", tuKhoa), ("@MaNguoiDung", nguoi.Ma),
            ("@VaiTro", nguoi.VaiTro), ("@Trang", trang), ("@KichThuoc", kichThuoc));
        var danhSach = bang.Rows.Cast<DataRow>().Select(r => new KhoaHocThongTin((int)r["Ma"], (int)r["MaGiangVien"],
            (string)r["TieuDe"], r["DanhMuc"] as string, r["MoTa"] as string, (bool)r["DaCongBo"])).ToList();
        return new TrangKhoaHoc(danhSach, bang.Rows.Count == 0 ? 0 : (int)bang.Rows[0]["Tong"]);
    }

    public int Them(KhoaHocYeuCau k, NguoiGoi nguoi) =>
        (int)_db.Query("sp_KhoaHoc_Them", ("@MaNguoiDung", nguoi.Ma), ("@TieuDe", k.TieuDe),
            ("@DanhMuc", GiaTri(k.DanhMuc)), ("@MoTa", GiaTri(k.MoTa)), ("@DaCongBo", k.DaCongBo)).Rows[0]["Ma"];

    public bool Sua(int ma, KhoaHocYeuCau k, NguoiGoi nguoi) =>
        CoThayDoi("sp_KhoaHoc_Sua", ("@Ma", ma), ("@MaNguoiDung", nguoi.Ma), ("@VaiTro", nguoi.VaiTro),
            ("@TieuDe", k.TieuDe), ("@DanhMuc", GiaTri(k.DanhMuc)), ("@MoTa", GiaTri(k.MoTa)), ("@DaCongBo", k.DaCongBo));

    public bool Xoa(int ma, NguoiGoi nguoi) =>
        CoThayDoi("sp_KhoaHoc_Xoa", ("@Ma", ma), ("@MaNguoiDung", nguoi.Ma), ("@VaiTro", nguoi.VaiTro));

    public List<BaiGiangThongTin> DanhSachBaiGiang(int maKhoaHoc, NguoiGoi nguoi) =>
        _db.Query("sp_BaiGiang_DanhSach", ("@MaKhoaHoc", maKhoaHoc), ("@MaNguoiDung", nguoi.Ma), ("@VaiTro", nguoi.VaiTro))
            .Rows.Cast<DataRow>().Select(r => new BaiGiangThongTin((int)r["Ma"], (string)r["TieuDe"],
                r["NoiDung"] as string, r["DuongDanVideo"] as string, (int)r["ThuTu"])).ToList();

    public bool ThemBaiGiang(int maKhoaHoc, BaiGiangYeuCau b, NguoiGoi nguoi) =>
        CoThayDoi("sp_BaiGiang_Them", ("@MaKhoaHoc", maKhoaHoc), ("@MaNguoiDung", nguoi.Ma), ("@VaiTro", nguoi.VaiTro),
            ("@TieuDe", b.TieuDe), ("@NoiDung", GiaTri(b.NoiDung)), ("@Video", GiaTri(b.DuongDanVideo)), ("@ThuTu", b.ThuTu));

    public bool SuaBaiGiang(int ma, BaiGiangYeuCau b, NguoiGoi nguoi) =>
        CoThayDoi("sp_BaiGiang_Sua", ("@Ma", ma), ("@MaNguoiDung", nguoi.Ma), ("@VaiTro", nguoi.VaiTro),
            ("@TieuDe", b.TieuDe), ("@NoiDung", GiaTri(b.NoiDung)), ("@Video", GiaTri(b.DuongDanVideo)), ("@ThuTu", b.ThuTu));

    public bool XoaBaiGiang(int ma, NguoiGoi nguoi) =>
        CoThayDoi("sp_BaiGiang_Xoa", ("@Ma", ma), ("@MaNguoiDung", nguoi.Ma), ("@VaiTro", nguoi.VaiTro));
}