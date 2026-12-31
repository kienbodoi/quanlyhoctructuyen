USE LMS;
GO
CREATE OR ALTER PROCEDURE sp_NguoiDung_Them
    @HoTen NVARCHAR(150), @Email NVARCHAR(255), @MatKhau NVARCHAR(255)
AS
    INSERT INTO NguoiDung (HoTen, Email, MatKhauMaHoa, VaiTro, BiKhoa)
    VALUES (@HoTen, @Email, @MatKhau, 'SinhVien', 0);
GO
CREATE OR ALTER PROCEDURE sp_NguoiDung_LayTheoEmail @Email NVARCHAR(255)
AS
    SELECT Ma, HoTen, Email, MatKhauMaHoa, VaiTro, BiKhoa
    FROM NguoiDung WHERE Email = @Email AND DaXoa = 0;
GO