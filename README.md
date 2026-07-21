# 🧟 SỐNG SÓT: SURVIVAL - FPS Horror Game for Mobile

## 📖 Giới Thiệu
**SỐNG SÓT: SURVIVAL** là một tựa game kinh dí góc nhìn thứ nhất (FPS) được thiết kế dành cho thiết bị di động. Người chơi sẽ phải sống sót từ 18:00 PM đến 06:00 AM trong một căn hộ bị xâm nhập bởi quái vật A-60 đáng sợ.

## 🎮 Gameplay
- **Thời gian tồn tại**: 18:00 PM - 06:00 AM (1 phút ngoài đời = 1 giờ trong game)
- **Quái vật**: A-60 - được phát hành vào ban đêm
- **Cơ chế tồn tại**: Trốn trong tủ quần áo, pha cà phê để hồi máu
- **Điều khiển**: Joystick ảo + vuốt camera trên di động

## 🕹️ Điều Khiển
- **Joystick (bên trái)**: Di chuyển nhân vật
- **Vuốt (bên phải)**: Xoay camera góc nhìn thứ nhất
- **Nút tương tác**: Bấm khi gần đồ vật (Pha cà phê, Trốn tủ, v.v.)

## 🏠 Bản Đồ
### Phòng Khách (Living Room)
- Sofa & Bàn trà
- Tivi cũ (phát tiếng nhiễu static)
- Đồng hồ treo tường
- Cửa sổ (Chớp sáng nhấp nháy)
- Máy pha cà phê: +15 HP (Hạn chế 30 giây)
- Tủ quần áo: Trốn quái vật A-60
- Cửa chính (Khóa)

### Phòng Ngủ (Bedroom)
- Giường ngủ
- Đèn ngủ & Công tắc
- Cửa nối phòng khách

## 📁 Cấu Trúc Dự Án
```
Assets/
├── Scripts/
│   ├── UI/
│   │   ├── MainMenuUI.cs
│   │   ├── InGameUI.cs
│   │   └── TutorialPanel.cs
│   ├── Player/
│   │   ├─��� PlayerController.cs
│   │   ├── PlayerHealth.cs
│   │   └── MobileInputHandler.cs
│   ├── Monsters/
│   │   └── MonsterA60.cs
│   ├── Map/
│   │   ├── InteractiveObject.cs
│   │   ├── CoffeeMachine.cs
│   │   ├── Wardrobe.cs
│   │   └── GameTimer.cs
│   └── Managers/
│       ├── GameManager.cs
│       └── AudioManager.cs
├── Prefabs/
├── Models/
└── Audio/
```

## 🛠️ Setup Hướng Dẫn

### 1. Clone Repository
```bash
git clone https://github.com/lmkhai012-ui/SongSot-Survival-FPS.git
cd SongSot-Survival-FPS
```

### 2. Mở trong Unity
- Unity Version: **2021.3 LTS** trở lên
- Mở folder dự án bằng Unity Hub
- Import tất cả assets

### 3. Tạo Scene
- **Scene 1: MainMenu** - Sảnh chính (MainMenuUI)
- **Scene 2: GameScene** - Gameplay chính (căn hộ 3D)

### 4. Setup Căn Hộ 3D
- Tạo Light (Directional Light) cho ánh sáng ban ngày/đêm
- Import hoặc tạo Models cho:
  - Sofa, Bàn trà, Tivi, Đồng hồ
  - Tủ quần áo, Máy pha cà phê
  - Giường ngủ, Đèn ngủ

### 5. Setup Điều Khiển
- Thêm **Joystick Asset** từ Asset Store (hoặc dùng Simple Mobile Controls)
- Gán script `MobileInputHandler` cho Camera
- Gán script `PlayerController` cho Player (CharacterController)

## 📝 Các Script Chính

### UI Scripts
- **MainMenuUI.cs**: Quản lý sảnh chính, nút bắt đầu & hướng dẫn
- **InGameUI.cs**: Hiển thị HP, thời gian, nút tương tác
- **TutorialPanel.cs**: Bảng hướng dẫn chi tiết

### Player Scripts
- **MobileInputHandler.cs**: Xử lý joystick & vuốt camera
- **PlayerController.cs**: Di chuyển, gravity
- **PlayerHealth.cs**: Hệ thống máu & chết

### Map Scripts
- **GameTimer.cs**: Chu kỳ ngày/đêm (18:00-06:00)
- **InteractiveObject.cs**: Base class cho vật tương tác
- **CoffeeMachine.cs**: Hồi +15 HP (cooldown 30s)
- **Wardrobe.cs**: Hệ thống trốn quái vật

### Monster Scripts
- **MonsterA60.cs**: AI quái vật - đuổi, tấn công, phát tiếng thở

## ⚙️ Cài Đặt Game

### Player Settings
- **Supported Orientations**: Portrait (dọc)
- **Resolution**: 1080 x 1920 (hoặc tự động)
- **Framerate**: 60 FPS

### Quality Settings
- Shadows: Low
- Anti-aliasing: 2x
- Để tối ưu hiệu suất trên di động

## 🎯 Tính Năng Chính
- ✅ Menu sảnh với tiêu đề đỏ nổi bật
- ✅ Hướng dẫn bảng (18:00-06:00, nghe tiếng thở → trốn tủ)
- ✅ Điều khiển joystick + vuốt camera
- ✅ Hệ thống máu (HP) & chế độ trốn
- ✅ Quái vật AI đuổi theo & tấn công
- ✅ Chu kỳ ngày/đêm động
- ✅ Vật tương tác (cà phê, tủ, đèn)
- ✅ Giao diện UI rõ ràng cho di động

## 🔧 Phát Triển Tiếp Theo
- [ ] Thêm models 3D chất lượng cao
- [ ] Sound design & nhạc nền kinh dí
- [ ] Hiệu ứng hình ảnh (gore, máu)
- [ ] Các cấp độ khó (Easy, Normal, Hard)
- [ ] Leaderboard & thống kê
- [ ] Hỗ trợ multiplayer (cùng chơi)

## 📞 Hỗ Trợ
Nếu có lỗi hoặc câu hỏi, vui lòng tạo **Issue** trên GitHub.

## 📄 Giấy Phép
MIT License - Tự do sử dụng cho mục đích cá nhân & thương mại

---

**Happy Survival! 🧟‍♂️**
