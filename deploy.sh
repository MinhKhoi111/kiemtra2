#!/bin/bash

# ================================================
# PCMSystem Auto-Deploy Script
# ================================================
# Run this script on your VPS as root
# ================================================

set -e

echo "======================================"
echo "🚀 PCMSystem Deployment Script"
echo "======================================"

# Variables
DOMAIN="ngominhkhoi.duckdns.org"
DUCKDNS_TOKEN="1097ce43-02e8-460b-81cd-6b712738dc03"
VPS_IP="103.77.172.153"
APP_DIR="/var/www/PCMSystem"
RELEASE_DIR="/var/www/pcm-release"
PORT=5203

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

log_info() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

log_warn() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# ================================================
# Step 1: Install .NET SDK
# ================================================
log_info "Step 1: Installing .NET SDK 10.0..."

apt update && apt upgrade -y
apt install -y wget apt-transport-https software-properties-common

if ! command -v dotnet &> /dev/null; then
    wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
    dpkg -i packages-microsoft-prod.deb
    rm packages-microsoft-prod.deb
    apt update
    apt install -y dotnet-sdk-10.0
    log_info ".NET SDK 10.0 installed successfully"
else
    log_info ".NET SDK already installed: $(dotnet --version)"
fi

# ================================================
# Step 2: Install DuckDNS
# ================================================
log_info "Step 2: Setting up DuckDNS..."

mkdir -p /opt/duckdns
cd /opt/duckdns

cat > duckdns.sh << DUCKEOF
#!/bin/bash
echo url="https://www.duckdns.org/update?domains=ngominhkhoi&token=${DUCKDNS_TOKEN}&ip=" | curl -s -K /dev/stdin
DUCKEOF

chmod 700 duckdns.sh

# Add cron job
echo "*/5 * * * * /opt/duckdns/duckdns.sh >> /var/log/duckdns.log 2>&1" >> /etc/crontab

# Start cron
service cron start 2>/dev/null || service cron restart 2>/dev/null || true

log_info "DuckDNS configured"

# ================================================
# Step 3: Install Nginx & Certbot
# ================================================
log_info "Step 3: Installing Nginx and Certbot..."

apt install -y nginx git certbot python3-certbot-nginx

log_info "Nginx and Certbot installed"

# ================================================
# Step 4: Upload and Setup Application
# ================================================
log_info "Step 4: Setting up application..."

mkdir -p /var/www
cd /var/www

# Check if application already exists
if [ -d "$APP_DIR" ] && [ -f "$APP_DIR/PCMSystem.csproj" ]; then
    log_info "Application found at $APP_DIR"
else
    log_error "Application not found at $APP_DIR"
    echo ""
    echo "📂 Hãy upload code lên VPS bằng một trong các cách sau:"
    echo ""
    echo "Cách 1: Copy toàn bộ folder PCMSystem từ máy local:"
    echo "   scp -r /path/to/PCMSystem/* root@${VPS_IP}:/var/www/PCMSystem/"
    echo ""
    echo "Cách 2: Sử dụng WinSCP:"
    echo "   Host: ${VPS_IP}"
    echo "   User: root"
    echo "   Password: [mật khẩu VPS]"
    echo "   Upload to: /var/www/PCMSystem"
    echo ""
    echo "Cách 3: Upload file zip và giải nén:"
    echo "   # Trên máy local:"
    echo "   zip -r PCMSystem.zip PCMSystem/"
    echo "   scp PCMSystem.zip root@${VPS_IP}:/var/www/"
    echo "   # Trên VPS:"
    echo "   cd /var/www"
    echo "   unzip -o PCMSystem.zip"
    echo ""
    echo "Sau khi upload xong, chạy lại script này:"
    echo "   cd /root && ./deploy.sh"
    echo ""
    exit 1
fi

if [ -d "$APP_DIR" ]; then
    cd $APP_DIR

    # Restore and publish
    log_info "Restoring dependencies..."
    dotnet restore

    log_info "Publishing application..."
    dotnet publish -c Release -o $RELEASE_DIR --runtime linux-x64

    # Copy database if exists
    if [ -f "$APP_DIR/pcmsystem.db" ]; then
        cp $APP_DIR/pcmsystem.db $RELEASE_DIR/
        log_info "Database copied to release directory"
    fi

    log_info "Application published to $RELEASE_DIR"
else
    log_error "Application directory not found at $APP_DIR"
    log_error "Please clone or copy your application to this directory"
fi

# ================================================
# Step 5: Configure Nginx
# ================================================
log_info "Step 5: Configuring Nginx..."

cat > /etc/nginx/sites-available/pcmsystem << NGINXEOF
server {
    listen 80;
    server_name ${DOMAIN};

    location / {
        proxy_pass http://localhost:${PORT};
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
        proxy_cache_bypass \$http_upgrade;
    }
}
NGINXEOF

ln -sf /etc/nginx/sites-available/pcmsystem /etc/nginx/sites-enabled/
rm -f /etc/nginx/sites-enabled/default 2>/dev/null || true

nginx -t
systemctl reload nginx

log_info "Nginx configured"

# ================================================
# Step 6: Create Systemd Service
# ================================================
log_info "Step 6: Creating systemd service..."

cat > /etc/systemd/system/pcmsystem.service << SERVICEEOF
[Unit]
Description=PCMSystem - Pickleball Club Manager
After=network.target

[Service]
WorkingDirectory=${RELEASE_DIR}
ExecStart=/usr/bin/dotnet ${RELEASE_DIR}/PCMSystem.dll --urls "http://0.0.0.0:${PORT}"
Restart=always
RestartSec=10
KillSignal=SIGINT
TimeoutStopSec=45
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_ROOT=/usr/share/dotnet

[Install]
WantedBy=multi-user.target
SERVICEEOF

systemctl daemon-reload
systemctl enable pcmsystem
systemctl start pcmsystem

log_info "Systemd service created and started"

# ================================================
# Step 7: Configure Firewall
# ================================================
log_info "Step 7: Configuring firewall..."

apt install -y ufw 2>/dev/null || true

ufw allow ssh
ufw allow http
ufw allow https
ufw allow ${PORT}/tcp 2>/dev/null || true
ufw --force enable 2>/dev/null || true

log_info "Firewall configured"

# ================================================
# Step 8: Summary
# ================================================
echo ""
echo "======================================"
echo "✅ Deployment Complete!"
echo "======================================"
echo ""
echo "📱 Your application is now accessible at:"
echo "   - http://${DOMAIN}"
echo "   - http://${DOMAIN}/swagger"
echo ""
echo "🔧 Useful commands:"
echo "   View logs:    journalctl -u pcmsystem -f"
echo "   Restart:      systemctl restart pcmsystem"
echo "   Stop:         systemctl stop pcmsystem"
echo "   Status:       systemctl status pcmsystem"
echo ""
echo "⚠️  Next steps:"
echo "   1. Verify DuckDNS is updating your IP"
echo "   2. (Optional) Run 'certbot --nginx -d ${DOMAIN}' for HTTPS"
echo "   3. Backup your database at ${RELEASE_DIR}/pcmsystem.db"
echo ""
echo "🎾 Good luck with your Pickleball Club Manager!"
echo "======================================"
