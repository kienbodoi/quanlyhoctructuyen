USE LMS;
GO
CREATE OR ALTER PROCEDURE sp_NguoiDung_TimKiem @TuKhoa NVARCHAR(100), @Trang INT, @KichThuoc INT
AS
    SELECT Ma, HoTen, Email, VaiTro, BiKhoa, COUNT(*) OVER() AS Tong
    FROM NguoiDung
    WHERE DaXoa = 0 AND (HoTen LIKE N'%' + @TuKhoa + N'%' OR Email LIKE N'%' + @TuKhoa + N'%')
    ORDER BY Ma
    OFFSET (@Trang - 1) * @KichThuoc ROWS FETCH NEXT @KichThuoc ROWS ONLY;
GO
CREATE OR ALTER PROCEDURE sp_NguoiDung_DoiVaiTro @Ma INT, @VaiTro NVARCHAR(20)
AS UPDATE NguoiDung SET VaiTro = @VaiTro, NgayCapNhat = SYSUTCDATETIME() WHERE Ma = @Ma;
GO
CREATE OR ALTER PROCEDURE sp_NguoiDung_Khoa @Ma INT, @BiKhoa BIT
AS UPDATE NguoiDung SET BiKhoa = @BiKhoa, NgayCapNhat = SYSUTCDATETIME() WHERE Ma = @Ma;

UPDATE NguoiDung SET VaiTro = 'QuanTri' WHERE Email = 'a@gmail.com';
SELECT Email, VaiTro FROM NguoiDung;