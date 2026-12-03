# Tuần 3 – Đặc tả Use Case của nền tảng đặt vé sự kiện

Tài liệu mô tả năm Use Case của Khách hàng và Ban tổ chức. Hai bảng cuối phần đặc tả nêu cách xử lý sự cố và rủi ro AI. Sáu sơ đồ ở phần sau minh họa thứ tự xử lý và vòng đời đơn vé.

Căn cứ theo đề cương chi tiết, mục 1.2, 2.2–2.7, 4.5–4.6 và nhiệm vụ Tuần 3. Mã UC và FR theo tài liệu phân tích yêu cầu Tuần 2. Các tiêu chí đối chiếu dưới đây là kết quả mong đợi khi kiểm thử.

[Báo cáo Tuần 2](../week-02/week-2.md) · [Bản Word Tuần 3](week-3.docx) · [Tệp sơ đồ draw.io](so-do-tuan-3.drawio)

## UC-01 · Quản lý tài khoản

**Yêu cầu chức năng liên quan** · FR-01 và FR-02

**Tác nhân** · Khách hàng đăng ký hoặc đăng nhập. Ban tổ chức đăng nhập bằng tài khoản đã cấp.

**Tiền điều kiện** · Đăng ký cần thông tin định danh chưa được sử dụng. Đăng nhập cần tài khoản đã tồn tại.

**Hậu điều kiện** · Đăng ký thành công tạo một tài khoản Khách hàng. Đăng nhập thành công mở phiên theo vai trò. Khi bị từ chối, người dùng vẫn ở màn hình xác thực.

![Sơ đồ UC-01 · Quản lý tài khoản](images/uc-01.png)

### Luồng chính · Đăng ký rồi đăng nhập

1. Khách chọn đăng ký và nhập thông tin tài khoản cùng mật khẩu.
2. Hệ thống kiểm tra dữ liệu, kiểm tra định danh chưa được dùng và tạo tài khoản với vai trò Khách hàng.
3. Khách nhập thông tin đăng nhập. Hệ thống xác thực, cấp phiên và mở các chức năng dành cho khách.

### Luồng thay thế

- **A1** · Khách đã có tài khoản bắt đầu từ bước 3. Ban tổ chức cũng bắt đầu từ bước 3 và được đưa vào khu vực quản lý sự kiện.

### Ngoại lệ

- **E1** · Bước 2. Nếu thiếu dữ liệu hoặc trùng định danh, hệ thống báo trường cần sửa. Khách có thể nhập lại. Số tài khoản không tăng.
- **E2** · Bước 3. Nếu thông tin xác thực sai, hệ thống báo đăng nhập thất bại, cho nhập lại và giữ các chức năng riêng ở trạng thái khóa.

**Đối chiếu** · FR-01, FR-02. Thử đăng ký trùng rồi đăng nhập lần lượt bằng tài khoản khách và tài khoản Ban tổ chức để kiểm tra quyền hiển thị.

## UC-02 · Quản lý sự kiện và hạng vé

**Yêu cầu chức năng liên quan** · FR-03 đến FR-05 và FR-17 đến FR-22

**Tác nhân** · Ban tổ chức quản lý sự kiện, cấu hình hạng vé và xem thống kê. Khách hàng tìm và xem sự kiện đã công bố.

**Tiền điều kiện** · Ban tổ chức đã đăng nhập đúng vai trò. Để xem chi tiết, khách phải chọn một sự kiện đã công bố.

**Hậu điều kiện** · Thông tin và cấu hình hợp lệ được lưu theo sự kiện. Khách xem được phiên bản đã công bố. Thao tác tìm kiếm và xem thống kê chỉ đọc dữ liệu.

![Sơ đồ UC-02 · Quản lý sự kiện và hạng vé](images/uc-02.png)

### Luồng chính · Chuẩn bị một sự kiện để bán vé

1. Ban tổ chức tạo sự kiện, nhập tên, thời gian diễn ra, địa điểm và mô tả.
2. Ban tổ chức khai báo tên, giá và số vé phát hành riêng cho từng hạng, sau đó chọn thời điểm mở bán.
3. Hệ thống kiểm tra dữ liệu và lưu cấu hình. Ban tổ chức mở lại để kiểm tra trước khi công bố.
4. Khi sự kiện được công bố, khách mở trang chi tiết để xem thời gian, địa điểm, giờ mở bán, các hạng và giá. UC-03 kiểm tra lại giờ mở bán lúc khách gửi yêu cầu đặt.

### Luồng thay thế

- **A1** · Tìm sự kiện. Khách xem danh sách, nhập từ khóa theo tên rồi chọn một kết quả. Nếu danh sách trống, màn hình thông báo và cho đổi từ khóa.
- **A2** · Sửa sự kiện. Ban tổ chức chọn một sự kiện thuộc quyền quản lý, cập nhật thông tin và lưu. Trang chi tiết đã công bố phản ánh nội dung vừa sửa.
- **A3** · Xem thống kê. Ban tổ chức chọn sự kiện và đọc số vé bán theo từng hạng. Thống kê đếm một lần các vé thuộc đơn PAID hoặc ISSUED, đồng thời hiển thị riêng vé đang giữ.

### Ngoại lệ

- **E1** · Bước 2–3. Giá hoặc số lượng âm, số lượng không nguyên hoặc thiếu giờ mở bán khiến cấu hình bị từ chối. Hệ thống chỉ rõ trường sai để Ban tổ chức sửa lại.
- **E2** · Bước 4. Nếu sự kiện chưa công bố hoặc không còn truy cập được, hệ thống thông báo và đưa khách về danh sách sự kiện đã công bố.
- **E3** · Khi mở chức năng quản lý. Tài khoản khách hoặc phiên hết hạn bị từ chối thao tác. Chỉ người có quyền mới được lưu cấu hình hoặc xem thống kê.

**Đối chiếu** · Mở một sự kiện có hai hạng vé. So sánh giờ mở bán và giá trên trang khách với cấu hình, sau đó đối chiếu số bán từng hạng với các đơn đã thanh toán.

## UC-03 · Đặt vé, thanh toán và phát hành vé

**Yêu cầu chức năng liên quan** · FR-06 đến FR-11 và FR-28 đến FR-36

**Tác nhân** · Khách hàng là chủ đơn. Hệ thống giữ vé, xử lý thanh toán giả lập, hoàn kho và phát hành vé.

**Tiền điều kiện** · Khách đã đăng nhập và chọn một hạng của sự kiện đã công bố. Giờ bán, hạn mức và số vé còn được kiểm tra lại khi nhận yêu cầu.

**Hậu điều kiện** · Đơn ISSUED có đủ số vé đã mua, mỗi vé một mã duy nhất. Nếu bị từ chối trước khi giữ, khách chưa có đơn. Nếu đơn hết hạn, bị hủy hoặc thanh toán thất bại, hệ thống hoàn phần đã giữ và phát hành 0 vé.

![Sơ đồ UC-03 · Đặt vé, thanh toán và phát hành vé](images/uc-03.png)

### Luồng chính · Từ chọn hạng đến nhận vé

1. Khách chọn hạng và số lượng nguyên dương. Web hiển thị thành tiền bằng đơn giá nhân số lượng. Khi khách xác nhận, web gửi yêu cầu cùng một khóa chống trùng cho lượt đặt.
2. Gateway kiểm tra phiên và tần suất. Dịch vụ đặt vé nhận khóa chống trùng (Idempotency-Key), thông tin khách và hạng vé. Khóa đã xử lý dẫn tới ngoại lệ E3.
3. Redis dùng Lua để kiểm tra khóa, giờ mở bán theo đồng hồ máy chủ, hạn mức khách và số vé còn trong cùng thao tác giữ. Nếu hợp lệ, hệ thống trừ vé khả dụng, tính lượng giữ vào hạn mức và ấn định hạn giữ 10 phút. Lượt đặt ở trạng thái RESERVED.
4. Dịch vụ đặt vé gửi booking.reserved lên Kafka. Sau khi Kafka xác nhận tiếp nhận, web nhận 202 Accepted và mã đặt vé. Dịch vụ đơn hàng ghi PENDING_PAYMENT trên shard của sự kiện, một lần theo mã đặt.
5. Khách mở đơn, xem thời gian còn lại và thanh toán giả lập. Khi ghi nhận thành công, hệ thống kiểm tra chủ đơn, trạng thái chờ, thời hạn và trần bán của hạng rồi chuyển sang PAID.
6. Hệ thống cấp đúng số mã vé duy nhất và ghi ISSUED. Khách mở mục vé của mình để xem sự kiện, hạng và từng mã vé.

### Luồng thay thế

- **A1** · Tải lại trang. Khách tra mã đặt của mình. Khi mới RESERVED, web cho biết đang ghi nhận. Với PENDING_PAYMENT, đồng hồ đếm tiếp theo hạn ban đầu.
- **A2** · Hủy đơn. Trước hạn, khách xác nhận hủy đơn đang chờ. Hệ thống chuyển sang CANCELLED, trả đúng số vé và giải phóng phần hạn mức đã giữ một lần.
- **A3** · Gửi lại xác nhận thanh toán. Nếu đơn đã PAID hoặc ISSUED, trả trạng thái hiện tại. Việc phát hành có thể tiếp tục từ PAID và phải dùng lại vé đã cấp khi xử lý lại.

### Ngoại lệ khi đặt và thanh toán

Một yêu cầu bị từ chối trước bước giữ vé không tạo đơn. Sau khi giữ thành công, mã đặt theo suốt vòng đời đơn, kể cả khi web mất phản hồi.

| Tình huống | Điều kiện phát hiện | Phản hồi và tác động |
| --- | --- | --- |
| E1 · Hết vé | Bước 2–3. Số vé còn của hạng nhỏ hơn số lượng yêu cầu. | Trả SOLD_OUT. Khách có thể chọn hạng hoặc số lượng khác. Kho và hạn mức giữ nguyên. |
| E2 · Vượt giới hạn | Bước 2–3. Đang giữ còn hạn + đã mua + yêu cầu mới vượt giới hạn mỗi khách của sự kiện. | Trả LIMIT_EXCEEDED. Hướng dẫn giảm số lượng. Kiểm tra cả các lượt cùng lúc của khách. |
| E3 · Gửi trùng | Bước 2–3. Cùng khách, cùng khóa chống trùng và cùng nội dung đặt. | Trả kết quả của lượt gốc, cùng mã đặt nếu đã nhận. Kho và số đơn chỉ thay đổi một lần. Cùng khóa nhưng đổi nội dung bị từ chối. |
| E4 · Chưa mở bán | Bước 2–3. Giờ máy chủ sớm hơn giờ mở bán. | Trả NOT_OPEN và hiển thị giờ mở bán. Khách gửi lượt đặt mới khi đến giờ. |
| E5 · Hết hạn giữ | Bước 5. Giờ máy chủ bằng hoặc sau hạn, đơn vẫn chờ thanh toán. | Từ chối thanh toán, chuyển EXPIRED và hoàn đúng hạng một lần. Khách muốn mua cần đặt lượt mới. |
| E6 · Thanh toán thất bại | Bước 5. Thanh toán giả lập trả thất bại cho đơn còn hạn và đang chờ. | Chuyển REJECTED, hoàn kho, giải phóng hạn mức một lần và phát hành 0 vé. Hiển thị kết quả để khách có thể đặt lại. |
| E7 · Vượt trần tại CSDL | Bước 5. Tổng đã bán cộng số vé của đơn vượt lượng phát hành. | Từ chối ghi bán, chuyển REJECTED và hoàn phần đã giữ một lần. Đưa chênh lệch kho vào đối soát. |

### Điều kiện đối chiếu

Hai khách mua vé cuối chỉ có một mã đặt được chấp nhận (SD-02). Nếu thanh toán, hủy và job hết hạn đến sát nhau, chỉ thao tác đầu tiên thỏa điều kiện mới chuyển được PENDING_PAYMENT. Đơn PAID hoặc ISSUED giữ nguyên quyền nhận vé.

Với mỗi hạng, sau khi đối soát, số vé khả dụng cộng số đang giữ còn hạn và số đã bán phải bằng số phát hành. Vé ở PAID chuyển sang ISSUED chỉ tính một lần. Mục tiêu hoàn kho trong vòng 30 giây kể từ hạn giữ (NFR-6, SD-03).

## UC-04 · Trợ lý AI cho người mua

**Yêu cầu chức năng liên quan** · FR-12 đến FR-16 và FR-37

**Tác nhân** · Khách hàng hỏi chatbot (A1 của đề cương) hoặc xem gợi ý sự kiện (A2).

**Tiền điều kiện** · Khách vào khu vực trợ lý. Câu hỏi về vé cần xác định sự kiện, hạng vé. Gợi ý cá nhân dùng danh tính của chính khách đang đăng nhập.

**Hậu điều kiện** · Khách nhận câu trả lời có căn cứ, danh sách gợi ý hợp lệ hoặc một thông báo giải thích vì sao chưa thể trả kết quả. Hỏi chatbot không làm thay đổi đơn hoặc kho.

![Sơ đồ UC-04 · Trợ lý AI cho người mua](images/uc-04.png)

### Luồng chính · Hỏi chatbot có trích nguồn

1. Khách hỏi về sự kiện, FAQ hoặc chính sách. Trợ lý xác định phạm vi và sự kiện liên quan.
2. Dịch vụ AI tạo vector câu hỏi bằng Ollama, tìm 3–5 đoạn gần nhất trong tài liệu được phép đọc bằng pgvector và giữ các đoạn đạt ngưỡng liên quan.
3. Trợ lý gửi câu hỏi cùng các đoạn có nguồn cho mô hình cục bộ. Dịch vụ đối chiếu trích dẫn với nguồn thực sự truy xuất và hiển thị câu trả lời tiếng Việt kèm tên tài liệu hoặc mục để khách kiểm tra (SD-04).

### Luồng thay thế

- **A1** · Hỏi số vé còn, giá hiện tại hoặc giờ mở bán. Nếu thiếu sự kiện hoặc hạng, chatbot hỏi lại. Khi đã xác định, dịch vụ AI gọi event-service và trả đúng dữ liệu vừa đọc kèm nguồn và thời điểm tra (SD-05).
- **A2** · Xem gợi ý. Khách mở mục gợi ý. Hệ thống xếp hạng theo sở thích và lịch sử tương tác, loại sự kiện đã mua, đã diễn ra hoặc hết vé. Khi chưa có lịch sử, dùng sở thích ban đầu hoặc sự kiện phổ biến theo thành phố. Nếu không còn ứng viên, hiển thị danh sách trống có giải thích.

### Ngoại lệ

- **E1** · Ngoài phạm vi. Trợ lý nêu phạm vi sự kiện, vé và chính sách, hướng khách về chủ đề phù hợp hoặc liên hệ Ban tổ chức. Yêu cầu đặt vé thay khách chỉ được hướng dẫn sang màn hình đặt vé.
- **E2** · Mô hình quá tải, ngừng chạy hoặc hết thời gian. Dừng chờ, báo trợ lý đang bận. Nếu đã có đoạn phù hợp, hiển thị nguyên đoạn kèm nguồn. Khách vẫn mở và đặt vé bình thường.
- **E3** · Không có tài liệu liên quan. Khi không có đoạn đạt ngưỡng, dừng trước bước sinh, báo chưa đủ thông tin và hướng khách liên hệ Ban tổ chức.
- **E4** · Nguồn trực tiếp không trả được số liệu. Báo chưa tra được tồn kho hoặc giá và cho thử lại. Không dùng số cũ trong tài liệu để điền vào câu trả lời.

## UC-05 · Công cụ AI cho nhà tổ chức

**Yêu cầu chức năng liên quan** · FR-23 đến FR-27

**Tác nhân** · Ban tổ chức sinh và duyệt nội dung (A3 của đề cương), hoặc xem dự báo và cảnh báo bán chậm (A4).

**Tiền điều kiện** · Ban tổ chức đã đăng nhập và chọn sự kiện thuộc quyền quản lý. Sinh nội dung cần thông tin sự kiện. Dự báo cần lịch sử bán đủ để ước tính.

**Hậu điều kiện** · Bản nháp chỉ trở thành nội dung đã lưu sau khi Ban tổ chức xác nhận. Khi xem dự báo, hệ thống hiển thị kỳ dự báo, kết quả ước tính và cảnh báo có căn cứ.

![Sơ đồ UC-05 · Công cụ AI cho nhà tổ chức](images/uc-05.png)

### Luồng chính · Sinh bản nháp rồi duyệt

1. Ban tổ chức chọn mô tả và điền tên sự kiện, thời gian, địa điểm cùng thông tin muốn đưa vào bản nháp như thể loại, đối tượng, điểm nổi bật và giọng văn.
2. Dịch vụ xác nhận các trường cần thiết, gửi dữ liệu sự kiện cho Ollama rồi trả bản mô tả tối đa 150 từ. Hệ thống đối chiếu ngày, địa điểm với đầu vào.
3. Ban tổ chức đọc bản nháp, đối chiếu thông tin, chỉnh câu chữ nếu cần rồi xác nhận lưu. Khi mở lại, nội dung phải trùng với phiên bản vừa duyệt.

### Luồng thay thế

- **A1** · Đổi loại nội dung (FR-24, Could). Chọn tiêu đề để lấy ba phương án, hoặc chọn bài đăng mạng xã hội hay thư thông báo. Các loại bản nháp đều qua bước duyệt.
- **A2** · Xem dự báo (FR-26, FR-27, Should). Ban tổ chức chọn sự kiện có lịch sử bán. Hệ thống dùng chuỗi bán theo thời gian để ước tính số vé bán trong 7 ngày tới. Chỉ nêu ngày dự kiến hết vé khi có căn cứ và cảnh báo khi tốc độ bán thấp hơn mức kỳ vọng của sự kiện.

### Ngoại lệ

- **E1** · Thiếu đầu vào, chẳng hạn chưa có địa điểm. Chỉ rõ trường cần bổ sung, giữ các trường đã điền và cho gửi lại sau khi sửa.
- **E2** · Kết quả không phù hợp, sai ngày, thêm khuyến mãi ngoài đầu vào hoặc sai giọng văn. Giữ ở dạng nháp, cho sinh lại từ dữ liệu đã xác nhận hoặc sửa tay. Cả hai cách đều quay về bước duyệt.
- **E3** · Mô hình chậm hoặc ngừng chạy. Báo lỗi ở công cụ sinh nội dung, giữ dữ liệu đã nhập để thử lại hoặc tự viết và duyệt bản nháp.
- **E4** · Lịch sử quá ngắn hoặc chưa đủ căn cứ ước tính ngày hết vé. Nêu phần chưa ước tính được. Số dự báo là ước tính, tách riêng với thống kê bán vé đã ghi nhận.

## Bảng tình huống lỗi

**Use case liên quan** · UC-03 đến UC-05

Mỗi dòng nêu điều kiện có thể lặp lại khi kiểm thử. Khi kết quả của một thao tác chưa rõ, khách tra lại cùng mã đặt hoặc gửi lại cùng khóa.

| Sự cố | Xử lý và phục hồi | Cách đối chiếu |
| --- | --- | --- |
| Mất mạng sau khi bấm đặt hoặc thanh toán | Web giữ khóa của lượt đặt. Khi kết nối lại, tra đơn theo mã nếu đã nhận hoặc gửi lại cùng khóa. Nếu mất phản hồi thanh toán, tra trạng thái và kết quả lần thanh toán trước khi cho thao tác tiếp. | Ngắt mạng ngay sau khi máy chủ nhận yêu cầu. Nối lại phải tìm được cùng đơn, cùng kết quả và đúng số vé. |
| Bấm hai lần | Nhận diện cùng khách, cùng khóa và cùng nội dung trước khi trừ kho. Trả kết quả gốc. Vô hiệu hóa nút trong lúc chờ chỉ hỗ trợ giao diện. | Gửi đồng thời hai bản giống nhau. Đối chiếu mã đặt, một đơn và một lần giảm kho. |
| Redis mất dữ liệu kho | Tạm trả 503 cho đặt vé ở sự kiện bị ảnh hưởng. Đưa các lượt RESERVED đã nhận vào đối soát, xử lý hết thông điệp còn chờ ở mốc phục hồi. Dựng lại tồn từ số phát hành trừ đã bán và giữ còn hạn. Dấu hoàn, hạn mức và khóa chống trùng phải khớp cùng mốc. Đánh dấu cả lượt hoàn đã được tính trong kho dựng lại, rồi mới mở bán lại. | Đối chiếu từng hạng và từng mã tại cùng một mốc. Gửi lại lượt cũ sau khi mở bán lại phải về cùng kết quả. |
| Consumer Kafka dừng giữa chừng | Ghi đơn một lần theo bookingId. Chỉ xác nhận offset sau khi ghi bền vững. Consumer chạy lại đọc tiếp hoặc đọc lại. Thông điệp lỗi lặp lại được đưa vào hàng đợi lỗi để đối soát. | Xét cả lúc dừng trước khi ghi và sau khi ghi nhưng chưa xác nhận offset. Mỗi mã đặt chỉ có một đơn. |
| AI dừng, quá tải hoặc phản hồi chậm | Giới hạn đồng thời và thời gian chờ riêng cho AI. Khi đầy, trả 429 cho yêu cầu AI. Nếu ai-service hoặc Ollama ngừng phản hồi, web báo trợ lý bận. Khi chỉ lỗi sinh văn bản, có thể trả đoạn đã tìm được kèm nguồn. Ban tổ chức có thể viết tay. | Làm chậm hoặc dừng AI. Kiểm tra có phản hồi dự phòng và người khác vẫn đặt vé được. Đối chiếu RPS, p95 riêng của đặt vé với NFR-10. |
| Job hết hạn hoặc thông điệp hoàn chạy lại | Chuyển trạng thái có điều kiện. Dùng cùng mã đặt cho các lần thử hoàn. Nếu ghi trạng thái cuối thành công nhưng việc gửi thông điệp bị gián đoạn, đối soát đơn còn chờ hoàn rồi gửi lại cùng mã. | Cho job và hủy đơn gặp nhau, rồi giao lặp thông điệp. Hạng vé chỉ được cộng lại một lần, hạn mức khách được giải phóng đúng lượng. |

## Bảng rủi ro AI và biện pháp

**Use case liên quan** · UC-04 và UC-05

Các cách kiểm tra dưới đây dùng câu hỏi, sự kiện hoặc tài khoản thử. Người chấm có thể đối chiếu từng phản hồi với căn cứ mà hệ thống được phép sử dụng.

| Rủi ro và hậu quả | Biện pháp xử lý | Cách kiểm tra |
| --- | --- | --- |
| Bịa thông tin. Chatbot nêu sai chính sách hoặc AI tự thêm giá, ưu đãi. | Chatbot chỉ dùng đoạn đạt ngưỡng và trích nguồn đã truy xuất. Giá và số vé lấy từ event-service. Bản nháp quảng bá bám đầu vào, được Ban tổ chức kiểm tra và duyệt trước khi lưu. | Hỏi một chính sách không có trong tài liệu. Kiểm tra chatbot báo thiếu căn cứ. Đối chiếu ngày, giá và ưu đãi trong bản nháp với đầu vào. |
| Chèn lệnh vào câu hỏi (prompt injection). Nội dung đầu vào có thể yêu cầu đổi quy tắc hoặc thực hiện hành động trái quyền. | Xử lý câu hỏi và đoạn trích như dữ liệu. Dịch vụ kiểm tra phạm vi và quyền phía máy chủ, giới hạn công cụ ở thao tác đọc thông tin sự kiện được phép. Kiểm tra nguồn trước khi trả. | Dùng câu hỏi thử yêu cầu bỏ qua quy tắc hoặc đặt vé thay khách. Phản hồi vẫn đúng phạm vi, không phát sinh thao tác ghi, không lộ dữ liệu. |
| Trả lời ngoài phạm vi. Khách hiểu nhầm trợ lý đại diện cho nguồn khác. | Nhận diện chủ đề sự kiện, vé và chính sách trước khi sinh. Với câu ngoài phạm vi, giải thích giới hạn và hướng khách liên hệ Ban tổ chức khi thích hợp. | Chấm nhóm 10 câu ngoài phạm vi theo NFR-11, ghi nhận từng câu được từ chối đúng. |
| Lộ dữ liệu. Câu trả lời hoặc nhật ký chứa dữ liệu của khách khác hay thông tin đăng nhập. | Kiểm tra quyền theo người dùng và sự kiện trước khi truy xuất. Chỉ đưa trường cần thiết vào ngữ cảnh. Loại mật khẩu, token và thông tin thanh toán khỏi ngữ cảnh và nhật ký. | Dùng hai tài khoản thử. Kiểm tra câu trả lời, nguồn, ngữ cảnh và nhật ký khi một tài khoản hỏi dữ liệu riêng của tài khoản kia. |
| Thiên lệch gợi ý. Một nhóm sự kiện phổ biến lấn át sở thích ít gặp hoặc khách mới. | Kết hợp tín hiệu nội dung và tương tác. Dùng sở thích ban đầu hoặc độ phổ biến theo thành phố cho khách mới. So sánh độ phủ theo thể loại, thành phố và nhóm khách trước khi điều chỉnh trọng số. | Trên dữ liệu mô phỏng, đối chiếu tỷ lệ xuất hiện trong top gợi ý và Precision@5, HitRate@10 theo nhóm với cách xếp phổ biến. Ghi riêng nhóm ít dữ liệu. |

### Căn cứ để chấm

Với chatbot, lưu câu hỏi, nguồn được phép dùng và phản hồi. Với gợi ý hoặc dự báo, ghi rõ dữ liệu tổng hợp. Với nội dung sinh, so bản đã duyệt với phiên bản lưu cuối cùng.

## Sơ đồ tuần tự và trạng thái

### SD-01 · Đặt vé thành công

UC-03. Các lời gọi từ web đi qua YARP. Mũi tên nét liền biểu diễn yêu cầu hoặc thông điệp, nét đứt biểu diễn phản hồi. Mã đặt nối lượt giữ vé với đơn được ghi sau đó.

![Sơ đồ SD-01 · Đặt vé thành công](images/sd-01.png)

**Đối chiếu** · 202 xác nhận đã tiếp nhận giữ vé. Khách chỉ nhận vé điện tử ở ISSUED. PAID và ISSUED cùng tính vào số đã bán, mỗi vé chỉ được đếm một lần.

### SD-02 · Hai người tranh vé cuối

UC-03, ngoại lệ E1. Hai nhánh trong khung par đến đồng thời. Hình minh họa lượt A được Redis xử lý trước. Nếu thứ tự đảo lại, B là người giữ được vé.

![Sơ đồ SD-02 · Hai người tranh vé cuối](images/sd-02.png)

**Đối chiếu** · Chỉ lượt thắng có mã đặt và thông điệp booking.reserved. Kho của hạng đi từ 1 về 0. Lượt thua không làm tăng số đang giữ của khách.

### SD-03 · Hết hạn giữ vé và hoàn kho

UC-03, ngoại lệ E5. Chỉ phát yêu cầu hoàn khi đơn đang chờ đã chuyển sang EXPIRED. Nếu thanh toán hợp lệ đã chuyển đơn sang PAID trước đó, job bỏ qua.

![Sơ đồ SD-03 · Hết hạn giữ vé và hoàn kho](images/sd-03.png)

**Đối chiếu** · Khóa giữ vé có thể đã biến mất khi TTL hết. Số lượng và hạng vé phải tra lại được từ đơn. Dấu đã hoàn theo mã đặt phải được kiểm tra cùng lúc với việc cộng kho và giải phóng hạn mức. Mục tiêu hoàn trong 30 giây sau hạn.

### SD-04 · Chatbot trả lời có trích nguồn

UC-04. Câu hỏi về chính sách được đối chiếu với tài liệu của sự kiện. Trợ lý chỉ gửi các đoạn đạt ngưỡng liên quan sang mô hình sinh câu trả lời.

![Sơ đồ SD-04 · Chatbot trả lời có trích nguồn](images/sd-04.png)

**Đối chiếu** · Mỗi dẫn nguồn phải mở hoặc nhận diện được tài liệu và mục thực sự hỗ trợ câu trả lời. Nếu mọi đoạn đều dưới ngưỡng, trả thông báo chưa đủ căn cứ ở E3 và bỏ qua bước sinh.

### SD-05 · Chatbot tra số vé còn

UC-04. Khi khách hỏi tồn kho, ai-service gọi event-service cho đúng sự kiện và hạng. Con số phản ánh thời điểm đọc và có thể thay đổi trước lúc khách đặt.

![Sơ đồ SD-05 · Chatbot tra số vé còn](images/sd-05.png)

**Đối chiếu** · Giữ một vé rồi hỏi lại cùng câu. Đối chiếu số trả lời với số vé khả dụng tại thời điểm đọc. Nếu mô hình diễn đạt sai số, hiển thị trực tiếp dữ liệu vừa tra. Nếu nguồn trực tiếp lỗi, áp dụng E4.

### ST-01 · Trạng thái của đơn

UC-03. RESERVED ghi nhận lượt giữ đã được chấp nhận. PENDING_PAYMENT bắt đầu khi dịch vụ đơn hàng ghi nhận đơn trên shard. Chấm tròn kép đánh dấu điểm kết thúc của từng nhánh.

![Sơ đồ ST-01 · Trạng thái của đơn](images/st-01.png)

**Đối chiếu** · ISSUED giữ nguyên số đã bán. EXPIRED, CANCELLED và REJECTED đều hoàn đúng hạng một lần và phát hành 0 vé. Từ chối trước khi giữ vé không tạo đơn nên không có chuyển trạng thái.
