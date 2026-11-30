# Namoz Monitor

Windows 11 uchun yengil dastur: namoz vaqtlari, vazifalar panelidagi vidjet va tizim monitoringi.
C# (WPF, .NET Framework 4.8). Tashqi kutubxonalar ishlatilmaydi.

## Imkoniyatlar

- Namoz vaqtlari internetsiz hisoblanadi (14 shahar), eslatma bildirishnomalari va azon ovozi
- Soat yonidagi vidjet: internet tezligi, CPU, RAM, keyingi namoz
- CPU, RAM va internet grafiklari, eng ko'p resurs ishlatayotgan dasturlar
- Kunlik va oylik trafik hisobi
- Fonda ishlash, Windows bilan birga ishga tushish

## Yig'ish va ishga tushirish

Visual Studio yoki .NET SDK shart emas: Windows ichidagi kompilyator ishlatiladi.

```powershell
powershell -ExecutionPolicy Bypass -File .\NamozMonitor\build.ps1
```

Natija: `NamozMonitor\dist\NamozMonitor.exe` (yonidagi `.config` fayli bilan birga saqlanadi).
Qayta yig'ishdan oldin ishlab turgan dasturdan chiqing.

| Parametr | Vazifasi |
|---|---|
| `--tray` | Oyna ochmasdan, fonda ishga tushadi |
| `--no-autostart` | Avto-start sozlamasiga tegmaydi (sinov uchun) |

Birinchi oddiy ishga tushishda avto-start yoqiladi; uni sozlamalardan o'chirish mumkin.

## Testlar

```powershell
powershell -ExecutionPolicy Bypass -File .\NamozMonitor\test.ps1
```

Testlar haqiqiy sozlama va trafik fayllariga yozmaydi. UI testi oynani ekrandan tashqarida ochadi,
shuning uchun testlar interaktiv Windows sessiyasida ishlatiladi.
Eslatma: kompyuterdagi uzoq vaqtli tizim ma'lumotlari (CPU, RAM, jarayonlar) ham o'qiladi.

C# 5 kompilyatori: `$"..."`, `?.`, `nameof` va `out var` ishlamaydi.
Kodlashni saqlash uchun fayllar UTF-8 da yoziladi.

## Tuzilishi

| Fayl (`NamozMonitor\src`) | Vazifasi |
|---|---|
| `Program.cs` | Ishga tushirish, bitta nusxa |
| `AppController.cs` | Qismlarni ulash, har soniyalik yangilash |
| `PrayerTimes.cs` | Astronomik hisob, shaharlar |
| `PrayerScheduler.cs` | Qachon eslatish kerakligi |
| `SystemStats.cs`, `ProcessMonitor.cs` | CPU, RAM, tarmoq, jarayonlar (Win32 API) |
| `ResourceWatcher.cs` | Yuqori yuklama ogohlantirishi |
| `TrafficLog.cs`, `Settings.cs`, `SafeFile.cs` | Ma'lumotlarni xavfsiz saqlash |
| `AzanPlayer.cs`, `Notifier.cs` | Azon va bildirishnomalar |
| `MainView.cs`, `MainWindow.xaml`, `Controls.cs`, `Theme.cs` | Asosiy oyna |
| `TaskbarWidget.cs`, `TrayIcon.cs` | Vidjet va tray |

Foydalanuvchi ma'lumotlari `%APPDATA%\NamozMonitor` papkasida:
`settings.txt`, `traffic.txt`, `error.log`.

## Namoz vaqtlarining aniqligi

Bomdod va Xufton burchagi 15.5°, Asr Hanafiy, Shomga +4 daqiqa. Bu qiymatlar
[islom.uz](https://islom.uz/taqvim/oylik) Toshkent taqvimiga moslab tanlangan.
Solishtirish faqat Toshkent, 2026-yil noyabrning 5 kuni uchun qilingan (farq ko'pi bilan 1 daqiqa).
Boshqa oylar va shaharlar tekshirilmagan. Masjidingiz taqvimidan farq bo'lsa,
sozlamalardagi daqiqalik tuzatishdan foydalaning.

## Cheklovlar

- Vidjet faqat asosiy monitorda. Windows 11 panel ichiga vidjet qo'shishga ruxsat bermaydi,
  shuning uchun u panel ustidagi alohida oyna.
- Trafik hisobi faqat dastur ishlab turganda yuritiladi va tanlangan tarmoq adapteridagi
  barcha trafikni (mahalliy tarmoq ham) sanaydi.
- Azon audiosi dasturga qo'shilmagan: faylni o'zingiz tanlaysiz.
