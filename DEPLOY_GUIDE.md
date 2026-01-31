# 🎾 Hướng dẫn Deploy PCMSystem lên VPS

## Thông tin VPS
- **IP:** 103.77.172.153
- **User:** root
- **Domain:** ngominhkhoi.duckdns.org

---

## 📋 Các bước thực hiện

### Bước 1: Kết nối VPS

```bash
# Kết nối SSH vào VPS
ssh root@103.77.172.153

# Nhập mật khẩu khi được yêu cầu
```

### Bước 2: Cài đặt .NET SDK trên VPS

```bash
# Cập nhập hệ thống
apt update && apt upgrade -y

# Cài đặt các package cần thiết
apt install -y wget apt-transport-https software-properties-common

# Thêm Microsoft repository
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Cài đặt .NET SDK 10.0
apt update
apt install -y dotnet-sdk-10.0

# Kiểm tra phiên bản
dotnet --version
```

### Bước 3: Cài đặt DuckDNS Script

```bash
# Tạo thư mục cho DuckDNS
mkdir -p /opt/duckdns
cd /opt/duckdns

# Tạo file duckdns script
cat > duckdns.sh << 'EOF'
#!/bin/bash
echo url="https://www.duckdns.org/update?domains=ngominhkhoi&token=1097ce43-02e8-460b-81cd-6b712738dc03&ip=" | curl -s -K /dev/stdin
EOF

# Phân quyền thực thi
chmod 700 duckdns.sh

# Tạo cron job chạy mỗi 5 phút
echo "*/5 * * * * /opt/duckdns/duckdns.sh >> /var/log/duckdns.log 2>&1" >> /etc/crontab

# Khởi động cron
service cron start
```

### Bước 4: Cài đặt Nginx và các công cụ cần thiết

```bash
# Cài đặt nginx
apt install -y nginx

# Cài đặt git (để clone code)
apt install -y git

# Cài đặt certbot cho SSL
apt install -y certbot python3-certbot-nginx
```

### Bước 5: Upload ứng dụng lên VPS

Có nhiều cách để upload code lên VPS:

#### Cách 1: Sử dụng SCP (Khuyến nghị - từ máy Windows)

```powershell
# Copy toàn bộ folder PCMSystem lên VPS
scp -r "C:\Users\Admin\Desktop\kiemtra2\PCMSystem\*" root@103.77.172.153:/var/www/PCMSystem/
```

#### Cách 2: Sử dụng WinSCP

1. Tải và cài đặt [WinSCP](https://winscp.net/)
2. Đăng nhập:
   - Host: `103.77.172.153`
   - User: `root`
   - Password: `[mật khẩu VPS]`
3. Kéo thả toàn bộ folder `PCMSystem` vào `/var/www/PCMSystem/`

#### Cách 3: Nén file và upload

```bash
# Trên máy Windows (PowerShell):
Compress-Archive -Path "C:\Users\Admin\Desktop\kiemtra2\PCMSystem\*" -DestinationPath "PCMSystem.zip"

# Upload lên VPS:
scp PCMSystem.zip root@103.77.172.153:/var/www/

# Trên VPS:
cd /var/www
unzip -o PCMSystem.zip
```

#### Cách 4: Sử dụng FileZilla

1. Tải FileZilla Client
2. Host: `sftp://103.77.172.153`
3. Username: `root`
4. Password: `[mật khẩu]`
5. Upload folder `PCMSystem` vào `/var/www/`

> ⚠️ **Lưu ý:** Đảm bảo upload đầy đủ các file bao gồm:
> - `appsettings.json`
> - `Program.cs`
> - `PCMSystem.csproj`
> - Thư mục `wwwroot/`
> - Database (nếu có): `pcmsystem.db`

### Bước 6: Build ứng dụng

```bash
# SSH vào VPS
ssh root@103.77.172.153

# Di chuyển đến thư mục ứng dụng
cd /var/www/PCMSystem

# Restore dependencies
dotnet restore

# Publish ứng dụng
dotnet publish -c Release -o /var/www/pcm-release --runtime linux-x64

# Copy database vào thư mục publish (nếu có)
cp pcmsystem.db /var/www/pcm-release/ 2>/dev/null || echo "No database file found"
```

### Bước 6: Cấu hình Nginx Reverse Proxy

```bash
# Tạo config cho website
cat > /etc/nginx/sites-available/pcmsystem << 'EOF'
server {
    listen 80;
    server_name ngominhkhoi.duckdns.org;

    location / {
        proxy_pass http://localhost:5203;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
EOF

# Kích hoạt config
ln -s /etc/nginx/sites-available/pcmsystem /etc/nginx/sites-enabled/

# Kiểm tra config
nginx -t

# Reload nginx
systemctl reload nginx
```

### Bước 7: Tạo Systemd Service

```bash
# Tạo service file
cat > /etc/systemd/system/pcmsystem.service << 'EOF'
[Unit]
Description=PCMSystem - Pickleball Club Manager
After=network.target

[Service]
WorkingDirectory=/var/www/pcm-release
ExecStart=/usr/bin/dotnet /var/www/pcm-release/PCMSystem.dll --urls "http://0.0.0.0:5203"
Restart=always
RestartSec=10
KillSignal=SIGINT
TimeoutStopSec=45
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_ROOT=/usr/share/dotnet

[Install]
WantedBy=multi-user.target
EOF

# Reload systemd
systemctl daemon-reload

# Khởi động service
systemctl start pcmsystem

# Kiểm tra trạng thái
systemctl status pcmsystem

# Enable service khởi động cùng hệ thống
systemctl enable pcmsystem
```

### Bước 8: Cấu hình Firewall

```bash
# Cài đặt ufw
apt install -y ufw

# Cho phép SSH
ufw allow ssh

# Cho phép HTTP và HTTPS
ufw allow http
ufw allow https

# Cho phép port 5203 (nếu cần)
ufw allow 5203

# Kích hoạt firewall
ufw --force enable
```

### Bước 9: (Tùy chọn) Cấu hình SSL miễn phí với Let's Encrypt

```bash
# Lấy SSL certificate
certbot --nginx -d ngominhkhoi.duckdns.org

# Chọn option 2 (Redirect all traffic to HTTPS)
```

---

## 🔧 Các lệnh quản lý

```bash
# Xem logs ứng dụng
journalctl -u pcmsystem -f

# Restart ứng dụng
systemctl restart pcmsystem

# Stop ứng dụng
systemctl stop pcmsystem

# Xem trạng thái
systemctl status pcmsystem

# Restart nginx
systemctl restart nginx

# Xem logs nginx
tail -f /var/log/nginx/access.log
tail -f /var/log/nginx/error.log

# Kiểm tra DuckDNS
cat /var/log/duckdns.log
```

---

## 📱 Truy cập ứng dụng

Sau khi hoàn thành, truy cập:
- **URL:** http://ngominhkhoi.duckdns.org
- **API Docs:** http://ngominhkhoi.duckdns.org/swagger

---

## 🔄 Cập nhật ứng dụng

```bash
# Dừng service
systemctl stop pcmsystem

# Backup database
cp /var/www/pcm-release/pcmsystem.db /var/www/pcm-release/pcmsystem.db.backup

# Pull code mới
cd /var/www/PCMSystem
git pull

# Build lại
dotnet publish -c Release -o /var/www/pcm-release --runtime linux-x64

# Copy lại database
cp /var/www/pcm-release/pcmsystem.db.backup /var/www/pcm-release/pcmsystem.db

# Khởi động lại service
systemctl start pcmsystem
```

---

## ⚠️ Lưu ý quan trọng

1. **Database:** Ứng dụng sử dụng SQLite, file `pcmsystem.db`. Hãy backup thường xuyên!
2. **Port:** Ứng dụng chạy trên port 5203 (có thể đổi trong service config)
3. **DuckDNS:** Script chạy mỗi 5 phút để cập nhật IP
4. **Memory:** .NET app cần ít nhất 512MB RAM

---

**Chúc bạn thành công! 🎾**
