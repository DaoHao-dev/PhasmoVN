# PhasmoVN 2.2

Launcher Việt hóa không chính thức cho **Phasmophobia trên Windows x64, Steam build 27442193**. Bản dịch thay 2.489 mục văn bản ở ngôn ngữ English. Có thể dùng phông sẵn có, phông viết tay Sổ Tay Việt hoặc bản không dấu.

![Trang chính của launcher](docs/launcher.png)

> **Chỉ dùng khi chơi đơn.** Bản dịch sửa tệp game và có thể khiến bạn bị cấm chơi mạng. Khôi phục bản gốc trước khi chơi mạng. Xem [quy tắc của Kinetic Games](https://www.kineticgames.co.uk/code-of-conduct).

## Cách dùng

1. Giải nén `PhasmoVN-2.2.zip`, đóng game và chạy `PhasmoVN-2.2.exe`.
2. Bấm **Cài đặt** để kiểm tra thư mục game. Nếu cần, chọn tệp `Phasmophobia.exe`.
3. Chọn **Sổ Tay Việt** để dùng chữ có dấu. Launcher sao lưu bản gốc và kiểm tra SHA-256 trước khi thay tệp.
4. Bấm **Esc** hoặc mũi tên quay lại rồi chọn **Chơi qua Steam**. Trong game, đặt ngôn ngữ văn bản thành **English**.
5. Để gỡ, đóng game rồi chọn **Cài đặt → Khôi phục bản gốc**.

![Trang cài đặt](docs/settings.png)

Launcher tự đọc logo và ảnh bìa từ thư viện Steam khi có. Ảnh trên minh họa giao diện khi Steam chưa lưu logo. Kho chỉ chứa mã nguồn, bản vá, phông và tài nguyên của launcher. Người dùng cần có game gốc.

Bản sao lưu nằm trong `PhasmoVN_Backup\27442193\resources.assets.bak` dưới thư mục game. Khi Steam cập nhật game, hãy xác minh tệp qua Steam. Tránh chép bản sao cũ vào bản mới. Xem [hướng dẫn đầy đủ](HUONG-DAN.txt).

## Biên dịch

Chạy PowerShell tại thư mục gốc trên Windows x64 có .NET Framework 4.8 và WPF.

```powershell
.\src\compile.ps1
.\work\qa.exe preview test
```

Kết quả là `PhasmoVN-2.2.exe`. Ba bản vá trong `patches/` cho phép biên dịch khi chưa cài game hay Python. Bài kiểm tra giao diện chạy cục bộ, không ghi vào game.

### Cập nhật bản dịch

Sửa các tệp `src/vi*.txt`, `src/ghosts.txt` và `src/odd.txt`. Dùng Python 3.11 trở lên với bản gốc đúng phiên bản. Thay đường dẫn ví dụ bằng đường dẫn thật trên máy.

```powershell
python -B src/build.py "D:\SteamLibrary\steamapps\common\Phasmophobia\PhasmoVN_Backup\27442193\resources.assets.bak"
.\src\compile.ps1
.\work\qa.exe roundtrip
```

Trình biên dịch ưu tiên bản vá mới trong `work/` nếu có `work/vn.gz`. Lệnh `roundtrip` cần game đã đóng và bản gốc hoặc bản sao lưu hợp lệ. Lệnh thử ba chế độ và khôi phục trên bản sao tạm. Chỉ cập nhật ba tệp `.gz` trong `patches/` sau khi kiểm tra thành công. Không đưa thư mục `work/` hay tệp game vào Git.

### Phông chữ

Sổ Tay Việt được phát triển từ [Caveat](https://github.com/google/fonts/tree/main/ofl/caveat) theo [SIL Open Font License 1.1](src/OFL-Caveat.txt). Phông được đóng gói cùng bản vá tùy chọn. Không cần cài phông vào Windows.
