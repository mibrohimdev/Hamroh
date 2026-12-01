using System.Collections.Generic;

namespace Hamroh.Localization
{
    public static partial class L
    {
        /// <summary>Settings page.</summary>
        static Dictionary<string, string[]> SettingsTexts()
        {
            return new Dictionary<string, string[]>
            {
                // Settings
                { "SettingsTitle", new[] { "Sozlamalar", "Созламалар", "Настройки" } },
                { "Language", new[] { "Til", "Тил", "Язык" } },
                { "BackgroundGroup", new[] { "Fon rejimi", "Фон режими", "Фоновый режим" } },
                { "AutoStart", new[] { "Windows bilan birga fonda ishga tushsin", "Windows билан бирга фонда ишга тушсин", "Запускать в фоне вместе с Windows" } },
                { "Widget", new[] { "Vazifalar panelidagi vidjet", "Вазифалар панелидаги виджет", "Виджет на панели задач" } },
                { "Bits", new[] { "Tezlik Mbit/s da", "Тезлик Mbit/s да", "Скорость в Mbit/s" } },
                { "ExitApp", new[] { "Dasturdan chiqish", "Дастурдан чиқиш", "Выйти из программы" } },
                { "BackgroundNote", new[] { "Oyna yopilsa ham dastur fonda ishlab turadi.", "Ойна ёпилса ҳам дастур фонда ишлаб туради.", "После закрытия окна программа продолжает работать в фоне." } },
                { "PrayerGroup", new[] { "Namoz vaqtlari", "Намоз вақтлари", "Время намаза" } },
                { "TabGeneral", new[] { "Umumiy", "Умумий", "Общие" } },
                { "TabPrayer", new[] { "Namoz", "Намоз", "Намаз" } },
                { "TabNotifications", new[] { "Bildirishnoma", "Билдиришнома", "Уведомления" } },
                { "TabWidget", new[] { "Vidjet", "Виджет", "Виджет" } },
                { "WidgetNote", new[] { "Vidjetda tezlik bosilsa Tarmoq, CPU va RAM bosilsa Tizim, namoz vaqti bosilsa Namoz sahifasi ochiladi.", "Виджетда тезлик босилса Тармоқ, CPU ва RAM босилса Тизим, намоз вақти босилса Намоз саҳифаси очилади.", "Нажатие на скорость открывает «Сеть», на CPU и RAM — «Систему», на время намаза — «Намаз»." } },
                { "SectionsGroup", new[] { "Ko'rsatiladigan bo'limlar", "Кўрсатиладиган бўлимлар", "Отображаемые разделы" } },
                { "ShowHomePlans", new[] { "Asosiy sahifada bugungi rejalar", "Асосий саҳифада бугунги режалар", "Планы на сегодня на главной" } },
                { "ShowHomeSystem", new[] { "Asosiy sahifada CPU, RAM va internet", "Асосий саҳифада CPU, RAM ва интернет", "CPU, RAM и интернет на главной" } },
                { "SectionsNote", new[] { "Yashirilgan bo'lim fonda ishlayveradi: eslatma va ogohlantirishlar keladi. Tarmoq sozlamalari Tarmoq sahifasining o'zida.", "Яширилган бўлим фонда ишлайверади: эслатма ва огоҳлантиришлар келади. Тармоқ созламалари Тармоқ саҳифасининг ўзида.", "Скрытый раздел продолжает работать в фоне: напоминания и предупреждения приходят. Настройки сети находятся на самой странице «Сеть»." } },
                { "CityLabel", new[] { "Shahar", "Шаҳар", "Город" } },
                { "MadhabLabel", new[] { "Mazhab (Asr vaqti)", "Мазҳаб (Аср вақти)", "Мазхаб (время Асра)" } },
                { "Hanafi", new[] { "Hanafiy", "Ҳанафий", "Ханафитский" } },
                { "Shafi", new[] { "Shofeiy", "Шофеий", "Шафиитский" } },
                { "MadhabNote", new[] { "Vaqtlar islom.uz hisobi bo'yicha. Shofeiy tanlansa faqat Asr o'zgaradi.", "Вақтлар islom.uz ҳисоби бўйича. Шофеий танланса фақат Аср ўзгаради.", "Расчёт как на islom.uz. При шафиитском мазхабе меняется только Аср." } },
                { "RemindLabel", new[] { "Oldindan eslatish", "Олдиндан эслатиш", "Напоминать заранее" } },
                { "RemindNone", new[] { "Kerak emas", "Керак эмас", "Не нужно" } },
                { "Minutes", new[] { "{0} daqiqa", "{0} дақиқа", "{0} мин." } },
                { "PrayerNotifications", new[] { "Namoz bildirishnomalari", "Намоз билдиришномалари", "Уведомления о намазе" } },
                { "NotificationSound", new[] { "Bildirishnoma ovozi", "Билдиришнома овози", "Звук уведомлений" } },
                { "ResourceAlerts", new[] { "CPU / RAM 90% dan oshsa ogohlantirish", "CPU / RAM 90% дан ошса огоҳлантириш", "Предупреждать, если CPU / RAM выше 90%" } },
                { "TestButton", new[] { "Sinov bildirishnomasini yuborish", "Синов билдиришномасини юбориш", "Отправить тестовое уведомление" } },
                { "AzanGroup", new[] { "Azon ovozi", "Азон овози", "Звук азана" } },
                { "AzanEnabled", new[] { "Namoz vaqtida azon chalinsin", "Намоз вақтида азон чалинсин", "Включать азан во время намаза" } },
                { "Clear", new[] { "Tozalash", "Тозалаш", "Очистить" } },
                { "Choose", new[] { "Tanlash", "Танлаш", "Выбрать" } },
                { "AzanFile", new[] { "Azon fayli", "Азон файли", "Файл азана" } },
                { "FajrAzanFile", new[] { "Bomdod uchun alohida azon", "Бомдод учун алоҳида азон", "Отдельный азан для фаджра" } },
                { "FajrSilent", new[] { "Bomdodda azon chalinmasin", "Бомдодда азон чалинмасин", "Не включать азан на фаджр" } },
                { "AzanVolume", new[] { "Ovoz balandligi", "Овоз баландлиги", "Громкость" } },
                { "AzanListen", new[] { "Eshitib ko'rish", "Эшитиб кўриш", "Прослушать" } },
                { "Stop", new[] { "To'xtatish", "Тўхтатиш", "Остановить" } },
                { "AzanEmpty", new[] { "Tanlanmagan — oddiy bildirishnoma", "Танланмаган — оддий билдиришнома", "Не выбран — обычное уведомление" } },
                { "FajrEmpty", new[] { "Tanlanmagan — umumiy azon chalinadi", "Танланмаган — умумий азон чалинади", "Не выбран — играет общий азан" } },
                { "FileMissing", new[] { "Fayl topilmadi — qayta tanlang", "Файл топилмади — қайта танланг", "Файл не найден — выберите заново" } },
                { "PickAzanTitle", new[] { "Azon faylini tanlang", "Азон файлини танланг", "Выберите файл азана" } },
                { "AudioFiles", new[] { "Audio fayllar", "Аудио файллар", "Аудиофайлы" } },
                { "OffsetsGroup", new[] { "Vaqtlarni tuzatish (daqiqa)", "Вақтларни тузатиш (дақиқа)", "Корректировка времени (мин.)" } },
            };
        }
    }
}
