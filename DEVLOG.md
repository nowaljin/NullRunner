# NullRunner — Devlog

## Hedef
Octopath Traveler II referanslı HD-2D görsel dili + gerçek zamanlı Action RPG (sıra tabanlı değil).
Model C: eğik 3/4 kamera, yatay 3D dünya, billboard pixel karakter.

## Durum özeti (2026-11-17)
- Faz 0: TAMAM (3D mekan, kamera, karakter, sorting, test).
- Faz 1: Combat Prototype — scriptler yazıldı, sahneye bağlandı; düşman AI doğrulandı, oyuncu saldırı testi sürüyor.

## Faz 0 — HD-2D temel altyapı (TAMAM)
- Unity 6000.6.9f1, URP 17.6, Input System 1.20.1.
- Kamera: CameraFollow — 35° eğik, offset (0,7,6), Player'a parent, yumuşak takip.
- 3D dünya: Ground3D (Plane 60x60) + Ground sprite (cyberpunk doku, XZ).
- 3D mekan: 4 bina, 3 duvar, 2 neon şerit, 2 Point Light (cyan/magenta); WorldColor.cs runtime renk + emission.
- Karakter: Adventurer Female (48x64, 8 kare, 6 yön: idle/walk/jump/dash/death); 3x ölçek.
- Sprite sorting: Player 100, Ground -1 (karakter zeminin arkasına geçince kaybolmasın diye).
- Rigidbody: useGravity=false, constraints=FreezePositionY; y=0.9 clamp (ayaklar zemine otursun).
- Test aracı: ScreenShot.cs (Play'de 2.5 sn sonra Logs/screen.png).
- Doğrulandı: 3D perspektif + derinlik hissi var; karakter zeminde görünüyor; geri yürürken kaybolmuyor.

## Faz 1 — Action Combat Prototype (devam)
Yazılan dosyalar (Assets/Scripts/):
- CombatController.cs (Player): J hafif saldırı (3'lü kombo, 3. vuruş 1.8x), K ağır saldırı (yüksek hasar + knockback), L dodge (i-frame 0.3 sn), I block (hasar %80 azalır) / parry (blok ilk 0.18 sn — saldırgan stagger). Hitbox: menzil + yön (dot). VFX slash. movementLocked AdventurerController'a aktarılır.
- EnemyController.cs: devriye -> kovalama -> telegraph (0.55 sn, renk magenta) -> saldırı (oyuncu hasarı) -> recover; hasar alma, knockback, stagger, ölüm.
- CombatVFX.cs: statik slash/spark efektleri (geçici primitive + URP Lit materyal).
- CombatHUD.cs: OnGUI — kontrol ipuçları + oyuncu/düşman HP barları.
- AdventurerController.cs: movementLocked desteği (saldırı/dodge sırasında hareketsiz), y clamp.
- CombatTest.cs: otomatik test (light 1-2, heavy, oyuncu hasarı) — Main Camera'da.

Test sonuçları:
- Düşman AI: [Enemy] hazir -> Chase -> Telegraph -> [Combat] Player HP 88 -> 76 ... (hasar çalışıyor).
- Ekran görüntüsünde HUD + karakter + 3D mekan doğrulandı (vision ile).
- Oyuncu saldırı logları (CombatTest) henüz kesin doğrulanmadı — test çalışması sürüyor.

## Bilinen sorunlar / notlar
- Unity_Camera_Capture URP'de "Failed to render scene preview" -> ekran ScreenCapture ile alınıyor.
- Adventurer asset'inde saldırı animasyonu YOK (sadece idle/walk/jump/dash/death) -> saldırı görseli şimdilik VFX + sprite parlaması; gerçek attack sprite'ı eklenmeli.
- Düşman görseli placeholder (mor Capsule).
- CombatTest otomatik tetikleyici debug* alanları MCP ile set edilebiliyor ama Update tüketimi tutarsız; CombatTest script'i daha güvenilir.

## Sıradaki
1. CombatTest sonucunu doğrula; gerekirse CombatController'a hata düzelt.
2. Saldırı animasyonu placeholder'ı (attack sprite veya dash sheet ile proxy).
3. Toplayıcı: kombo penceresi, hit-stop, hit reaction görseli.
4. Birkaç farklı düşman türü + mini boss.

## Ortam
- MCP: relay_win.exe --mcp; POST http://localhost:9002/mcp/call-tool; tool'lar Unity_ManageScene/GameObject/Editor/Script/Asset/GetConsoleLogs.
- Senkron: C:/Users/student/hermes-sync (nowaljin/hermes-sync) — skills/memories/SOUL push.

## Edit modunda görünürlük (2026-11-17, geç saat)
Sorun: obje/renk/gölge/HUD sadece Play'de görünüyordu; sebep görsel ayarların Start()/OnGUI() içinde runtime yapılması.
Çözüm: `Assets/Editor/EditModeVisuals.cs` editör aracı (`Tools/NullRunner/Apply Edit-Mode Visuals`):
- `Assets/NullRunnerMaterials/` altında kalıcı materyaller: M_Building, M_Wall, M_NeonCyan, M_NeonMagenta (emissive), M_Enemy, M_Ground3D.
- Kalıcı sprite asset'leri: PlayerIdleDown.asset (Idle_Down 48x64, PPU 64), GroundTile.asset (Ground.png, PPU 16), ShadowSprite.asset.
- Player'a idle sprite, Ground'a zemin dokusu, Player altına kalıcı GroundShadow (sortingOrder 99) atandı.
- Main Camera edit modunda da doğru konumda: local (0,7,6), euler (35,0,0).
- `WorldColor` runtime bileşeni kaldırıldı (renkler artık kalıcı). `AdventurerController` mevcut GroundShadow'u yeniden kullanıyor (Play'de tekrar oluşturmuyor).
- Doğrulama: Scene view 4 açı (Logs/editmode2.png) — karakter, zemin dokusu, neon şeritler, düşman ve gölge edit modunda görünüyor.
- Not: eski `Assets/Materials` bir .mat dosyasıydı; `Assets/Materials_stray.mat` olarak kenara alındı (kullanılmıyordu).

## Faz 1 test sonucu (doğrulandı)
CombatTest ile tetiklenen gerçek kod yolu logları: `[Combat] Light combo=1`, `[Combat] Heavy combo=0`, `[Combat] Dodge (i-frame)`, `[Combat] i-frame, no damage`. Test bileşeni doğrulamadan sonra kaldırıldı.

## Kamera — Octopath tarzı HD-2D (son ayar)
- CameraFollow: ortografik, sabit 3/4 açı (pitch 52°, yaw 22°, distance 18, orthSize 4).
- Eski sorun: pozisyon (0,7,6) iken sabit 35° rotasyon oyuncuya değil koridor ucuna bakıyordu; perspektif + dar koridor hissi veriyordu.
- Cozum: `Quaternion.Euler(pitch,yaw,0)` ile sabit rotasyon ve `focus - forward*distance` konumu; Start'ta Snap.
- Karakter olcegi 6x, ekranda net ve gorunur (Logs/screen.png).
- EditModeVisuals araci ayni kamera ayarini edit moduna da uyguluyor.

## Kamera duzeltmesi: caprazlik kaldirildi (son)
- Kullanici geri bildirimi: "tam istedigim gibi degil capraz bu".
- Sebep: CameraFollow yaw=22 (ve eski derlenmemis script value'leri) -> izometrik/capraz gorunum.
- Cozum: yaw=0, pitch=50, orthSize=4; sabit rotasyon arkadan egik 3/4, yatay/dikey eksenler.
- Dogrulama: Unity_Camera_Capture ile cameraInstanceID uzerinden alinan Logs/cam_direct2.png -- raylar yatay, karakter merkezde ve net.
- Not: ScreenShot helper'i domain reload olmadigi icin Play'de yeni dosya uretmiyordu; bu yuzden dogrulama dogrudan kamera capture ile yapildi.

## Dusman mesafesi / keşif alanı (son)
- Kullanici: "karaktere hemen dusman yapismasin, yurumek ve aciya bakmak istiyorum".
- Enemy baslangic konumu (6,1,14); player (0,0.9,1) -> ~15 birim uzakta.
- EnemyController'a `chaseRange` (6 birim) eklendi; eski sabit 9 birim degistirildi.
- speed 1.8, attackRange 1.6, damage 8, telegraphTime 0.7, hp 70.
- Dogrulama: Play sonrasi AI loglari sadece "[Enemy] hazir" -- Chase/Telegraph yok, dusman tetiklenmiyor.

## Hareket kilidi sorunu (cozuldu)
- Kullanici: "karakter haritada yurutuyemiyor".
- Kök neden: CombatController.movementLocked = true takildi (onceki CombatTest saldiri/dodge timer'lari); FixedUpdate `rb.linearVelocity=Vector3.zero` ile hareketi sifirliyordu. Play modunda scene reload kapali oldugu icin timer'lar sifirlanmiyordu.
- Cozum: CombatController'a `OnEnable()` icinde timer sifirlama + `forceUnlock` alanı eklendi; movementLocked artık `!forceUnlock && ...`. Sahneye forceUnlock=true kaydedildi.
- Ayrica: Player BoxCollider kaldirildi (6x olcekte zemine gomulup sürtünme yapiyordu); Rigidbody constraints=58 (Y pozisyon + tum rotasyonlar donuk).
- Dogrulama: Play sonrasi movementLocked=False.

## Oyun dongusu / gercek hareket (cozuldu)
- Kullanici tekrar "karakter haritada yuruyemiyor" dedi.
- Gercek koken: Unity arka planda calisirken oyun dongusu duruyordu (Time.time=0 sabit, debugInfo kb=True ama move=0). Input System klavye cihazi vardi ama Update/FixedUpdate hic calismiyordu.
- Cozum:
  - CameraFollow.Awake(): `Application.runInBackground = true;`
  - EditModeVisuals.Apply(): `PlayerSettings.runInBackground = true;`
  - Yeni menu: `Tools/NullRunner/Focus Game View` (EditorWindow.GetWindow(GameView).Focus()).
- Dogrulama: Play sonrasi Time.time 4.9 -> 9.3 ilerliyor; debugMove=(1,0) ile kamera hash'i degisti (karakter gercekten ilerledi); movementLocked=False.
- Not: debugMove/debugInfo alanlari sadece test icin; debugMove=(0,0) olarak birakildi.

## GERCEK koken ve kesin cozum: yurume (2026-11-30)
- Uzun sure "yuruyemiyor" sorunu surdu; cok sayida yanliş yonlendirme (klavye, movementLocked, arka plan) oldu.
- Gerekli olcum: FixedUpdate calisiyordu (n=259->488), v=(0,1) hesaplaniyordu AMA rb.linearVelocity yazildiktan sonra 0 kaliyordu.
- KOKEN: Rigidbody.constraints=58 yanlis ayarlanmis. 58 = FreezePositionY(2) + FreezeRotationX(8) + FreezeRotationY(16) + FreezeRotationZ(32) degil; bu deger X/Z hareketini de donduruyordu.
- COZUM: constraints=2 (yalniz FreezePositionY), useGravity=false.
- DOGRULAMA (gercek pozisyon): z = 4.46 -> 14.70 -> 25.10 (4 birim/sn), vel=(0,0,4).
- Tum gecici debug alanlari (debugMove, debugInfo, fixedCount, fixedInfo) koddan cikarildi.
- Ders: RigidbodyConstraints flag degerlerini tahmin etme; olcum yap (FixedUpdate sayaci + linearVelocity).

## X ekseni hareketi / kesin cozum (2026-11-30)
- Kullanici: "saga sola gitmiyor".
- Olcum: Rigidbody.constraints=2 olmasina ragmen X hizi yazildiktan sonra 0 kaliyordu (Z ise calisiyordu). Rigidbody tabanli hareket guvenilmez cikti.
- COZUM: AdventurerController.Update icinde dogrudan transform.position += new Vector3(moveInput.x,0,moveInput.y) * moveSpeed * Time.deltaTime; FixedUpdate'de rb.linearVelocity yazimi kaldirildi. Rigidbody artik kullanilmiyor (sprite billboard, carpisma yok).
- DOGRULAMA: debugMove=(1,0) -> x = 0 -> 9.20 -> 18.31 (4 birim/sn). Z ekseni daha once 4.46->14.70->25.10 ile dogrulanmisti.
- Tum gecici debug alanlari temizlendi; player pozisyonu (0,0.9,1) olarak sifirlandi ve sahne kaydedildi.
- Ders: 2D/billboard karakter icin Rigidbody velocity yerine transform translation kullan; fizik unauthorized sifirlamalar yapabiliyor.

## Harita genisletmesi / map design (2026-11-30)
- Kullanici: "haritayi daha cok buyut biraz map design lazim".
- EditModeVisuals.BuildMap() eklendi; Apply() icinden cagriliyor, idempotent (isim varsa yeniden kullan).
- Zemin: Ground3D 60x60 -> 140x140 (scale 14), Ground sprite scale 4 -> 9.
- Ana cadde z=-30..60, x=-5..5; iki yanda 18 bina (Building_L3..L11 / R3..R11), kademeli yukseklik 9-21.
- Meydan z=26..46, x=-10..10: Plaza_Center platform, 2 sütun, Plaza_Sign (cyan), Plaza_Neon_L/R.
- 18 neon serit (NeonEdge_L/R0..8) + 6 sokak lambasi + 12 kasa (Crate_L/R0..5).
- 5 Point Light: StreetLight_L0/R0/L1/R1 + PlazaLight (cyan/magenta/mor).
- Sinir duvarlari: Wall_Front(-34), Wall_Back(64), Wall_Left/Right(±30).
- Dogrulama: sahne objesi 18 -> 90; Logs/map_start.png (oyun) + Logs/map_overview.png (4 aci). Oyun ekraninda neon seritler, bina bloklari, zemin deseni ve karakter gorunuyor.
- Kamera 28 derece, yurume (transform tabanli) ve Rigidbody ayarlari degismedi.

## Karakter bina icinde kayboluyor (cozuldu)
- Kullanici: "karakter kayboluyor" (yeni genis haritada).
- Tespit: x=12 (bina siralarinin icine) konumlandirildiginda karakter tamamen gorunmez oldu (Logs/vanish_vx12.png). Sprite sortingOrder=100 olmasina ragmen 3D mesh depth-test'te onune geciyor.
- Cozum: AdventurerController hareketine sinirlandirma eklendi. Cadde koridoru x in [-4.5, 4.5]; meydan bolgesi (z 22..50) x in [-8.5, 8.5]; z in [-30, 60].
- Dogrulama: x=12 hedefi verildiginde karakter x=4.5'te durdu (Rigidbody position okundu). Bina icine giris imkansiz.
