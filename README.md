# DinoRun — Game 2D Endless Runner (Unity 6 & C#)

Dự án game 2D pixel-art chạy vô tận (**Endless Runner**) được xây dựng bằng **Unity 6 (`6000.3.30f1`)** và **C#**, tập trung vào cảm giác điều khiển mượt, cấu trúc code rõ ràng theo từng module và áp dụng các kỹ thuật phổ biến trong làm game Unity 2D.

---

## Tính năng chính

- **Looping Parallax Background (2 Sprite nối đuôi nhau):** Map pixel-art nhiều lớp (Bầu trời, Mây, Núi, Mặt đất) cuộn vô tận theo tốc độ Parallax khác nhau bằng cơ chế 2 Sprite nối đuôi không hở khe (`LoopingBackground`, `MapController`), kết hợp 1 `BoxCollider2D` mặt đất cố định.
- **Chu kỳ Ngày ↔ Đêm theo mốc điểm:** Tự động chuyển màu mượt mà cho Camera và các lớp map cứ mỗi **100 điểm** (`0–99` Ngày → `100–199` Đêm → `200–299` Ngày, lặp liên tục) thông qua `DayNightCycle`.
- **Spawner sử dụng Object Pooling:** Hệ thống **Object Pooling** dùng `Queue` khởi tạo sẵn (pre-warm) (`ObstaclePool`, `ObstacleSpawner`, `Hazard`) để sinh và tái sử dụng các Prefab chướng ngại vật & quái (`Crate`, `CrateDouble`, `Frog` có animation, `Eagle` bay 2 độ cao), tự tăng tốc độ dần theo thời gian và không gọi `Instantiate`/`Destroy` liên tục trong lúc chơi.
- **Điều khiển Player mượt & Animation 2D:** Sử dụng **Unity New Input System** và **Legacy 2D Physics** (`PlayerController`) gồm: nhảy biến thiên độ cao (hỗ trợ *coyote time* & *jump buffer*), rơi nhanh trên không (*fast-fall*), cúi xuống tự thu nhỏ `BoxCollider2D` để chui qua Đại bàng bay cao, đồng bộ với máy trạng thái **Animator** (`Dino_Run`, `Dino_Jump`, `Dino_Crouch`).
- **Vòng lặp game, Âm thanh & Giao diện (uGUI / TextMesh Pro):** Màn hình chờ bấm `Space` để bắt đầu, va chạm Trigger kích hoạt Game Over, tính điểm theo thời gian & lưu kỷ lục High Score bằng `PlayerPrefs`, nút `RESTART` tái sử dụng toàn bộ Object Pool tức thì, nút `QUIT` thoát game (`GameHUDController`), cùng hệ thống quản lý nhạc nền BGM & hiệu ứng SFX (`AudioManager`).

---

## Phím điều khiển

| Hành động | Phím bấm |
| :--- | :--- |
| **Bắt đầu game** | `Space` |
| **Nhảy** *(nhấn nhanh để nhảy thấp, giữ lâu hơn để nhảy cao)* | `Space`, `W`, hoặc `Mũi tên Lên` |
| **Cúi** *(trên mặt đất)* / **Rơi nhanh** *(trên không)* | Giữ `Mũi tên Xuống`, `S`, hoặc `Left Ctrl` |
| **Chơi lại** *(khi Game Over)* | `Space`, `R`, hoặc bấm nút `RESTART` |
| **Thoát game** | Bấm nút `QUIT` |

---

## Cấu trúc thư mục chính

```text
Assets/
├── Animations/
│   ├── Enemies/         # Animation & Animator Controller của Frog, Eagle
│   └── Player/          # Dino_Run, Dino_Jump, Dino_Crouch & PlayerAnimator
├── Audio/               # Nhạc nền (MusicBackGround) & SFX (CrackEgg, Jump, Hurt, Tap)
├── Prefabs/Hazards/     # Prefab Crate, CrateDouble, Frog, Eagle
├── Scenes/
│   └── SampleScene.unity
├── Scripts/
│   ├── Core/            # GameManager.cs, AudioManager.cs
│   ├── Map/             # LoopingBackground.cs, MapController.cs, DayNightCycle.cs
│   ├── Obstacles/       # Hazard.cs, ObstaclePool.cs, ObstacleSpawner.cs
│   ├── Player/          # PlayerController.cs
│   └── UI/              # GameHUDController.cs
├── enemy/               # Sprite sheet quái (Frog, Eagle)
├── map/                 # Sprite nền (Trời, Mây, Núi, Mặt đất)
├── obstacle/            # Sprite thùng gỗ (Crate)
└── player/              # Sprite sheet khủng long (Move)
```

---

## Cách tải và chạy dự án

1. Clone repository về máy:
   ```bash
   git clone https://github.com/vuthelong123/DinoRun.git
   ```
2. Mở thư mục dự án trong **Unity Hub** bằng phiên bản **Unity `6000.3.30f1`** (hoặc bản Unity 6 tương thích).
3. Mở scene `Assets/Scenes/SampleScene.unity` và nhấn **Play** để chơi thử.
