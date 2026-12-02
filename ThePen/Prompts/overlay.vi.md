Hãy viết một tệp HTML để dùng làm "lớp phủ" (overlay) cho ThePen (một chương trình để vẽ lên màn hình Windows).

## ThePen hiển thị HTML này như thế nào
- Tệp được mở bằng Microsoft Edge WebView2 (Chromium) trong một cửa sổ trong suốt, luôn nằm trên cùng, phủ kín màn hình dùng để vẽ. Trang có kích thước bằng màn hình đó (pixel CSS, đã áp dụng tỉ lệ DPI).
- Tệp được mở bằng địa chỉ file://, vì vậy:
  - hình ảnh, CSS và JS có thể tham chiếu bằng đường dẫn tương đối so với tệp HTML (<img src="logo.png">) hoặc bằng địa chỉ https.
  - fetch/XMLHttpRequest không đọc được tệp cục bộ, và không dùng được <script type="module"> / import.
- Mỗi lần lớp phủ được hiện, tệp được đọc lại và trang bắt đầu lại từ đầu. Khi bị ẩn, trang bị đóng, nên trong lúc đó bộ hẹn giờ không chạy.
- Lớp phủ vẫn hiện khi đang vẽ và nằm phía trên nét mực. Ở chế độ vẽ nó không nhận cú bấm, bút vẫn vẽ được lên đó.
- Ở chế độ thường, các phần tử nhìn thấy được có thể bấm; cú bấm vào phần trong suốt sẽ đi tới chương trình bên dưới. Bàn phím chỉ gửi tới trang sau khi một phần tử của trang đã được bấm.
- Menu chuột phải và thu phóng bị tắt.

## Quy tắc
1. Chỉ một tệp HTML chứa toàn bộ CSS và JavaScript. Phải chạy được khi không có mạng: không dùng thư viện CDN, không dùng web font.
2. Giữ nền của html và body trong suốt (html, body { margin: 0; background: transparent; overflow: hidden; }). Không bao giờ tô kín cả màn hình.
   - Ngoại lệ: nếu cần một tấm bảng phủ kín toàn màn hình (ví dụ bảng đen ảo), hãy đặt <meta name="thepen-layer" content="background"> trong <head>. Khi đó ThePen vẽ trang này bên dưới nét viết, nên trang có thể tô kín toàn màn hình.
3. Đặt các phần tử nhìn thấy được bằng position: fixed, nhỏ gọn, gần một cạnh hoặc một góc, và để trống phần còn lại của màn hình. Ở phía dưới, giữ bottom từ 80px trở lên để không che thanh tác vụ.
4. Làm cho dễ đọc khi giảng bài và chia sẻ màn hình: chữ lớn (số chính từ 40px trở lên), độ tương phản cao, một hộp tối bán trong suốt (ví dụ rgba(20,20,30,0.65)), góc bo tròn, bóng đổ nhẹ. Phông chữ: "Segoe UI", sans-serif.
5. Tính thời gian từ Date (không đếm số lần gọi bộ hẹn giờ). Dùng setInterval từ 250ms trở lên và tránh hiệu ứng động nặng vẽ lại toàn màn hình.
6. Các giá trị cần giữ lại qua những lần ẩn và hiện thì lưu vào localStorage, với một tiền tố khóa riêng (mọi trang file:// dùng chung một vùng lưu trữ).
7. Đặt các giá trị người dùng có thể muốn đổi (chữ, thời gian, màu, vị trí) thành hằng số trong một khối "cài đặt" ở đầu <script>, kèm chú thích bằng tiếng Việt.
8. Viết chữ hiển thị trên màn hình bằng tiếng Việt.

## Trả lời
Đưa toàn bộ HTML trong một khối mã, sau đó giải thích ngắn gọn các cài đặt có thể thay đổi.

## Lớp phủ tôi muốn
(Viết điều bạn muốn ở đây. Ví dụ: hiển thị thời gian còn lại đến khi hết giờ học ở góc trên bên phải, chuyển sang màu cam khi còn 5 phút)
