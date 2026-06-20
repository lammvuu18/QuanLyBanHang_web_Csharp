# Hệ Thống Quản Lý Bán Hàng - WinForms C# (`QLBanHang_BTL`)

Dự án Hệ thống Quản lý Bán hàng được xây dựng bằng ngôn ngữ C# trên nền tảng .NET WinForms, áp dụng kiến trúc phần mềm 3 lớp tách biệt nhằm tối ưu hóa việc quản lý các hoạt động kinh doanh hàng ngày của một cửa hàng thực tế.

---

## ✨ Các Tính Năng Chính

Hệ thống cung cấp đầy đủ các nhóm chức năng nghiệp vụ cốt lõi bao gồm:
1. **Quản lý danh mục sản phẩm**: Hỗ trợ phân loại và tổ chức các nhóm hàng hóa một cách khoa học (Thêm, sửa, xóa, tìm kiếm danh mục).
2. **Quản lý sản phẩm**: Lưu trữ chi tiết thông tin sản phẩm (Mã sản phẩm, tên, đơn giá, số lượng tồn kho, loại sản phẩm).
3. **Quản lý khách hàng**: Theo dõi lịch sử và thông tin liên hệ của khách hàng mua sắm tại cửa hàng.
4. **Quản lý nhân viên**: Quản lý thông tin đội ngũ nhân sự và gắn trách nhiệm nhân viên phụ trách trên từng hóa đơn.
5. **Quản lý hóa đơn bán hàng (Trung tâm)**: Hỗ trợ tạo mới hóa đơn, chọn khách hàng - nhân viên, thêm/xóa sản phẩm, tự động tính tổng tiền và lưu lịch sử giao dịch.
6. **Thống kê & Xuất báo cáo**: Tổng hợp doanh thu bán hàng theo ngày hoặc theo tháng và hỗ trợ kết xuất dữ liệu trực tiếp ra file Excel.

---

## Kiến Trúc Phần Mềm

Dự án được thiết kế chuẩn theo **Mô hình kiến trúc 3 lớp (3-Layer Architecture)** giúp giảm sự phụ thuộc chặt chẽ giữa các thành phần, tăng khả năng bảo trì và mở rộng:

- **DAL (Data Access Layer)**: Lớp chịu trách nhiệm tương tác trực tiếp với Cơ sở dữ liệu, áp dụng phương pháp Entity Framework Code First.
- **BLL (Business Logic Layer)**: Lớp xử lý các quy tắc nghiệp vụ, kiểm tra tính hợp lệ của dữ liệu đầu vào và làm cầu nối giữa UI và DAL (Có áp dụng mô hình Interface - Implement kết hợp Dependency Injection).
- **UI (User Interface)**: Giao diện người dùng trực quan được thiết kế bằng WinForms (gồm các Form như `frmMain`, `frmCategory`, `frmProduct`, `frmCustomer`, `frmStaff`, `frmInvoice`, `frmMoneyReport`).

### Sơ đồ thực thể dữ liệu (Entity Model)
Hệ thống quản lý mối quan hệ chặt chẽ giữa các thực thể:
- `Category` 1 - n `Product`
- `Customer` 1 - n `Invoice`
- `Staff` 1 - n `Invoice`
- `Invoice` 1 - n `InvoiceDetail` n - 1 `Product`

---

## Công Nghệ Sử Dụng

- **Ngôn ngữ**: C# (.NET)
- **Công nghệ giao diện**: Windows Forms (WinForms)
- **ORM / Database**: Entity Framework Code First / SQL Server
- **Tiện ích mở rộng**: Thư viện xuất báo cáo Excel (EPPlus / Microsoft.Office.Interop.Excel)

---

## Hướng Dẫn Cài Đặt & Chạy Dự Án

### Yêu cầu hệ thống
- Môi trường Windows.
- .NET Framework hoặc .NET Core tương thích.
- SQL Server LocalDB hoặc SQL Server Management Studio (SSMS).
