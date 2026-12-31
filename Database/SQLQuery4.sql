USE LMS;
GO
CREATE OR ALTER PROCEDURE sp_KhoaHoc_TimKiem @TuKhoa NVARCHAR(100), @MaNguoiDung INT, @VaiTro NVARCHAR(20), @Trang INT, @KichThuoc INT
AS
    SELECT Ma, MaGiangVien, TieuDe, DanhMuc, MoTa, DaCongBo, COUNT(*) OVER() AS Tong
    FROM KhoaHoc
    WHERE DaXoa = 0 AND (TieuDe LIKE N'%' + @TuKhoa + N'%' OR DanhMuc LIKE N'%' + @TuKhoa + N'%')
      AND (@VaiTro = 'QuanTri' OR (@VaiTro = 'GiangVien' AND MaGiangVien = @MaNguoiDung)
           OR (@VaiTro = 'SinhVien' AND DaCongBo = 1))
    ORDER BY Ma DESC
    OFFSET (@Trang - 1) * @KichThuoc ROWS FETCH NEXT @KichThuoc ROWS ONLY;
GO
CREATE OR ALTER PROCEDURE sp_KhoaHoc_Them @MaNguoiDung INT, @TieuDe NVARCHAR(200), @DanhMuc NVARCHAR(100), @MoTa NVARCHAR(MAX), @DaCongBo BIT
AS
    INSERT INTO KhoaHoc (MaGiangVien, TieuDe, DanhMuc, MoTa, DaCongBo)
    VALUES (@MaNguoiDung, @TieuDe, @DanhMuc, @MoTa, @DaCongBo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Ma;
GO
CREATE OR ALTER PROCEDURE sp_KhoaHoc_Sua @Ma INT, @MaNguoiDung INT, @VaiTro NVARCHAR(20), @TieuDe NVARCHAR(200), @DanhMuc NVARCHAR(100), @MoTa NVARCHAR(MAX), @DaCongBo BIT
AS
    UPDATE KhoaHoc SET TieuDe = @TieuDe, DanhMuc = @DanhMuc, MoTa = @MoTa, DaCongBo = @DaCongBo, NgayCapNhat = SYSUTCDATETIME()
    WHERE Ma = @Ma AND DaXoa = 0 AND (@VaiTro = 'QuanTri' OR MaGiangVien = @MaNguoiDung);
    SELECT @@ROWCOUNT AS SoDong;
GO
CREATE OR ALTER PROCEDURE sp_KhoaHoc_Xoa @Ma INT, @MaNguoiDung INT, @VaiTro NVARCHAR(20)
AS
    UPDATE KhoaHoc SET DaXoa = 1, NgayXoa = SYSUTCDATETIME()
    WHERE Ma = @Ma AND DaXoa = 0 AND (@VaiTro = 'QuanTri' OR MaGiangVien = @MaNguoiDung);
    SELECT @@ROWCOUNT AS SoDong;
GO
CREATE OR ALTER PROCEDURE sp_BaiGiang_DanhSach @MaKhoaHoc INT, @MaNguoiDung INT, @VaiTro NVARCHAR(20)
AS
    SELECT b.Ma, b.TieuDe, b.NoiDung, b.DuongDanVideo, b.ThuTu
    FROM BaiGiang b JOIN KhoaHoc k ON k.Ma = b.MaKhoaHoc
    WHERE b.MaKhoaHoc = @MaKhoaHoc AND b.DaXoa = 0 AND k.DaXoa = 0
      AND (@VaiTro = 'QuanTri' OR k.MaGiangVien = @MaNguoiDung)
    ORDER BY b.ThuTu;
GO
CREATE OR ALTER PROCEDURE sp_BaiGiang_Them @MaKhoaHoc INT, @MaNguoiDung INT, @VaiTro NVARCHAR(20), @TieuDe NVARCHAR(200), @NoiDung NVARCHAR(MAX), @Video NVARCHAR(500), @ThuTu INT
AS
    INSERT INTO BaiGiang (MaKhoaHoc, TieuDe, NoiDung, DuongDanVideo, ThuTu)
    SELECT Ma, @TieuDe, @NoiDung, @Video, @ThuTu FROM KhoaHoc
    WHERE Ma = @MaKhoaHoc AND DaXoa = 0 AND (@VaiTro = 'QuanTri' OR MaGiangVien = @MaNguoiDung);
    SELECT @@ROWCOUNT AS SoDong;
GO
CREATE OR ALTER PROCEDURE sp_BaiGiang_Sua @Ma INT, @MaNguoiDung INT, @VaiTro NVARCHAR(20), @TieuDe NVARCHAR(200), @NoiDung NVARCHAR(MAX), @Video NVARCHAR(500), @ThuTu INT
AS
    UPDATE b SET TieuDe = @TieuDe, NoiDung = @NoiDung, DuongDanVideo = @Video, ThuTu = @ThuTu, NgayCapNhat = SYSUTCDATETIME()
    FROM BaiGiang b JOIN KhoaHoc k ON k.Ma = b.MaKhoaHoc
    WHERE b.Ma = @Ma AND b.DaXoa = 0 AND k.DaXoa = 0 AND (@VaiTro = 'QuanTri' OR k.MaGiangVien = @MaNguoiDung);
    SELECT @@ROWCOUNT AS SoDong;
GO
CREATE OR ALTER PROCEDURE sp_BaiGiang_Xoa @Ma INT, @MaNguoiDung INT, @VaiTro NVARCHAR(20)
AS
    UPDATE b SET DaXoa = 1, NgayXoa = SYSUTCDATETIME()
    FROM BaiGiang b JOIN KhoaHoc k ON k.Ma = b.MaKhoaHoc
    WHERE b.Ma = @Ma AND b.DaXoa = 0 AND k.DaXoa = 0 AND (@VaiTro = 'QuanTri' OR k.MaGiangVien = @MaNguoiDung);
    SELECT @@ROWCOUNT AS SoDong;
GO