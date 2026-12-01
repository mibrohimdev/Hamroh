using System;
using System.Collections.Generic;

namespace NamozMonitor
{
    /// <summary>
    /// Interface and notification texts in three languages.
    /// Each row follows the order of Codes: Uzbek (Latin), Uzbek (Cyrillic), Russian.
    /// </summary>
    public static class L
    {
        public static readonly string[] Codes = { "uz", "uz-Cyrl", "ru" };
        /// <summary>Language names are always shown in their own script.</summary>
        public static readonly string[] LanguageNames = { "O'zbekcha", "Ўзбекча", "Русский" };

        static int current;

        public static string Language
        {
            get { return Codes[current]; }
            set { current = Math.Max(0, Array.IndexOf(Codes, value)); }
        }

        public static string T(string key)
        {
            return Table[key][current];
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        public static string Prayer(int index)
        {
            return current == 0 ? PrayerCalculator.Names[index] : Prayers[current - 1][index];
        }

        /// <summary>Hijri month name; months are numbered from 1.</summary>
        public static string HijriMonth(int month)
        {
            return HijriMonths[current][month - 1];
        }

        // Order of rows follows Codes
        static readonly string[][] HijriMonths =
        {
            new[] { "Muharram", "Safar", "Rabiul avval", "Rabiul oxir", "Jumadul avval", "Jumadul oxir",
                    "Rajab", "Sha'bon", "Ramazon", "Shavvol", "Zulqa'da", "Zulhijja" },
            new[] { "Муҳаррам", "Сафар", "Рабиул аввал", "Рабиул охир", "Жумадул аввал", "Жумадул охир",
                    "Ражаб", "Шаъбон", "Рамазон", "Шаввол", "Зулқаъда", "Зулҳижжа" },
            new[] { "Мухаррам", "Сафар", "Раби аль-авваль", "Раби ас-сани", "Джумада аль-уля", "Джумада ас-сани",
                    "Раджаб", "Шаабан", "Рамадан", "Шавваль", "Зуль-каада", "Зуль-хиджа" }
        };

        /// <summary>Settings store the Latin city name; this is for display only.</summary>
        public static string CityName(string name)
        {
            string[] translated;
            return current > 0 && Cities.TryGetValue(name, out translated) ? translated[current - 1] : name;
        }

        static readonly string[][] Prayers =
        {
            new[] { "Бомдод", "Қуёш", "Пешин", "Аср", "Шом", "Хуфтон" },
            new[] { "Фаджр", "Восход", "Зухр", "Аср", "Магриб", "Иша" }
        };

        // Order: Uzbek (Cyrillic), Russian
        static readonly Dictionary<string, string[]> Cities = new Dictionary<string, string[]>
        {
            { "Toshkent", new[] { "Тошкент", "Ташкент" } },
            { "Andijon", new[] { "Андижон", "Андижан" } },
            { "Namangan", new[] { "Наманган", "Наманган" } },
            { "Farg'ona", new[] { "Фарғона", "Фергана" } },
            { "Qo'qon", new[] { "Қўқон", "Коканд" } },
            { "Guliston", new[] { "Гулистон", "Гулистан" } },
            { "Jizzax", new[] { "Жиззах", "Джизак" } },
            { "Samarqand", new[] { "Самарқанд", "Самарканд" } },
            { "Buxoro", new[] { "Бухоро", "Бухара" } },
            { "Navoiy", new[] { "Навоий", "Навои" } },
            { "Qarshi", new[] { "Қарши", "Карши" } },
            { "Termiz", new[] { "Термиз", "Термез" } },
            { "Urganch", new[] { "Урганч", "Ургенч" } },
            { "Nukus", new[] { "Нукус", "Нукус" } }
        };

        public static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            // Menu and pages
            { "NavHome", new[] { "Asosiy", "Асосий", "Главная" } },
            { "NavSystem", new[] { "Tizim", "Тизим", "Система" } },
            { "NavSettings", new[] { "Sozlama", "Созлама", "Настройки" } },

            // Home page
            { "BetweenPrayers", new[] { "Namoz oralig'i", "Намоз оралиғи", "Между намазами" } },
            { "CurrentPrayer", new[] { "Hozir {0} vaqti", "Ҳозир {0} вақти", "Сейчас время: {0}" } },
            { "UntilPrayer", new[] { "{0}gacha", "{0}гача", "далее: {0}" } },
            { "Elapsed", new[] { "{0}% o'tdi", "{0}% ўтди", "прошло {0}%" } },
            { "Cores", new[] { "{0} yadro", "{0} ядро", "Ядер: {0}" } },
            { "Internet", new[] { "Internet", "Интернет", "Интернет" } },
            { "Online", new[] { "Ulangan", "Уланган", "Подключено" } },
            { "Offline", new[] { "Tarmoq yo'q", "Тармоқ йўқ", "Нет сети" } },
            { "Today", new[] { "Bugun", "Бугун", "Сегодня" } },
            { "ThisMonth", new[] { "Shu oy", "Шу ой", "За месяц" } },

            // System page
            { "SystemTitle", new[] { "Tizim — oxirgi 60 soniya", "Тизим — охирги 60 сония", "Система — последние 60 секунд" } },
            { "Programs", new[] { "Dasturlar", "Дастурлар", "Программы" } },
            { "SortRam", new[] { "RAM bo'yicha", "RAM бўйича", "По RAM" } },
            { "SortCpu", new[] { "CPU bo'yicha", "CPU бўйича", "По CPU" } },
            { "ProcessName", new[] { "Nomi", "Номи", "Название" } },
            { "Processor", new[] { "Protsessor (CPU)", "Процессор (CPU)", "Процессор (CPU)" } },
            { "Memory", new[] { "Xotira (RAM)", "Хотира (RAM)", "Память (RAM)" } },
            { "Peak", new[] { "Eng yuqori", "Энг юқори", "Пик" } },

            // Settings
            { "SettingsTitle", new[] { "Sozlamalar", "Созламалар", "Настройки" } },
            { "Language", new[] { "Til", "Тил", "Язык" } },
            { "BackgroundGroup", new[] { "Fon rejimi", "Фон режими", "Фоновый режим" } },
            { "AutoStart", new[] { "Windows bilan birga fonda ishga tushsin", "Windows билан бирга фонда ишга тушсин", "Запускать в фоне вместе с Windows" } },
            { "Widget", new[] { "Vazifalar panelidagi vidjet", "Вазифалар панелидаги виджет", "Виджет на панели задач" } },
            { "Bits", new[] { "Tezlik Mbit/s da", "Тезлик Mbit/s да", "Скорость в Mbit/s" } },
            { "ExitApp", new[] { "Dasturdan chiqish", "Дастурдан чиқиш", "Выйти из программы" } },
            { "BackgroundNote", new[] { "Oyna yopilsa ham dastur fonda ishlab turadi.", "Ойна ёпилса ҳам дастур фонда ишлаб туради.", "После закрытия окна программа продолжает работать в фоне." } },
            { "PrayerGroup", new[] { "Namoz va bildirishnomalar", "Намоз ва билдиришномалар", "Намаз и уведомления" } },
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

            // Ramadan and Hijri date
            { "RamadanGroup", new[] { "Ramazon va hijriy sana", "Рамазон ва ҳижрий сана", "Рамадан и дата по хиджре" } },
            { "RamadanMode", new[] { "Ramazon rejimi", "Рамазон режими", "Режим Рамадана" } },
            { "SaharRemindLabel", new[] { "Saharlikka eslatma (Bomdoddan oldin)", "Саҳарликка эслатма (Бомдоддан олдин)", "Напоминание о сухуре (до фаджра)" } },
            { "HijriAdjustLabel", new[] { "Hijriy sanani tuzatish", "Ҳижрий санани тузатиш", "Поправка даты по хиджре" } },
            { "NoAdjustment", new[] { "Tuzatishsiz", "Тузатишсиз", "Без поправки" } },
            { "DaysOffset", new[] { "{0} kun", "{0} кун", "{0} дн." } },
            { "HijriDate", new[] { "{0}-{1} {2}", "{0}-{1} {2}", "{0} {1} {2}" } },
            { "HijriToday", new[] { "Bugun: {0}.", "Бугун: {0}.", "Сегодня: {0}." } },
            { "RamadanNow", new[] { "Hozir Ramazon oyi.", "Ҳозир Рамазон ойи.", "Сейчас месяц Рамадан." } },
            { "RamadanStarts", new[] { "Ramazon boshlanishi (taxminan): {0}.", "Рамазон бошланиши (тахминан): {0}.", "Начало Рамадана (примерно): {0}." } },
            { "HijriHint", new[] { "Rasmiy e'lon farq qilsa, sanani tuzating.", "Расмий эълон фарқ қилса, санани тузатинг.", "Если официальная дата отличается, внесите поправку." } },
            { "RamadanDay", new[] { "Ramazon, {0}-kun", "Рамазон, {0}-кун", "Рамадан, день {0}" } },
            { "FastTimes", new[] { "Saharlik {0} gacha · Iftor {1}", "Саҳарлик {0} гача · Ифтор {1}", "Сухур до {0} · Ифтар {1}" } },
            { "UntilIftar", new[] { "Iftorgacha", "Ифторгача", "До ифтара" } },
            { "UntilSaharEnd", new[] { "Saharlik tugashiga", "Саҳарлик тугашига", "До конца сухура" } },
            { "Sahar", new[] { "Saharlik", "Саҳарлик", "Сухур" } },
            { "Iftar", new[] { "Iftor", "Ифтор", "Ифтар" } },
            { "SaharTitle", new[] { "Saharlik vaqti", "Саҳарлик вақти", "Время сухура" } },
            { "SaharBody", new[] { "Saharlik {0} da tugaydi", "Саҳарлик {0} да тугайди", "Сухур заканчивается в {0}" } },
            { "SaharEndsTitle", new[] { "Saharlik tugashiga {0} daqiqa qoldi", "Саҳарлик тугашига {0} дақиқа қолди", "До конца сухура {0} мин." } },
            { "IftarSoonTitle", new[] { "Iftorga {0} daqiqa qoldi", "Ифторга {0} дақиқа қолди", "До ифтара {0} мин." } },
            { "SaharOverTitle", new[] { "Saharlik tugadi — {0} vaqti kirdi", "Саҳарлик тугади — {0} вақти кирди", "Сухур окончен — {0}: время намаза наступило" } },
            { "IftarTitle", new[] { "Iftor vaqti — {0} kirdi", "Ифтор вақти — {0} кирди", "Время ифтара — {0}" } },

            // Tray and widget menu
            { "Open", new[] { "Ochish", "Очиш", "Открыть" } },
            { "ToggleWidget", new[] { "Vidjetni ko'rsatish / yashirish", "Виджетни кўрсатиш / яшириш", "Показать / скрыть виджет" } },
            { "HideWidget", new[] { "Vidjetni yashirish", "Виджетни яшириш", "Скрыть виджет" } },
            { "ResetPosition", new[] { "Joyini tiklash", "Жойини тиклаш", "Вернуть на место" } },
            { "StopAzan", new[] { "Azonni to'xtatish", "Азонни тўхтатиш", "Остановить азан" } },
            { "Exit", new[] { "Chiqish", "Чиқиш", "Выход" } },
            { "TrayLeft", new[] { "{0} qoldi", "{0} қолди", "осталось {0}" } },

            // Notifications
            { "ReminderTitle", new[] { "{0} namoziga {1} daqiqa qoldi", "{0} намозига {1} дақиқа қолди", "{0}: намаз через {1} мин." } },
            { "ReminderBody", new[] { "Vaqti: {0}", "Вақти: {0}", "Время: {0}" } },
            { "PrayerTitle", new[] { "{0} vaqti kirdi", "{0} вақти кирди", "{0}: время намаза наступило" } },
            { "TestBody", new[] { "Bildirishnomalar ishlayapti.", "Билдиришномалар ишлаяпти.", "Уведомления работают." } },
            { "AzanFailed", new[] { "Azon faylini chalib bo'lmadi", "Азон файлини чалиб бўлмади", "Не удалось воспроизвести файл азана" } },
            { "HintTitle", new[] { "Namoz Monitor fonda ishlayapti", "Namoz Monitor фонда ишлаяпти", "Namoz Monitor работает в фоне" } },
            { "HintBody", new[] { "Ochish uchun vidjet yoki tray belgisini bosing.", "Очиш учун виджет ёки трей белгисини босинг.", "Чтобы открыть, нажмите на виджет или значок в трее." } },
            { "HighLoad", new[] { "Tizim yuklamasi yuqori", "Тизим юкламаси юқори", "Высокая нагрузка на систему" } },
            { "NoAzanTitle", new[] { "Azon fayli tanlanmagan", "Азон файли танланмаган", "Файл азана не выбран" } },
            { "NoAzanBody", new[] { "Hozir bildirishnoma ohangi chalinyapti. Azon eshitish uchun «Tanlash» tugmasi bilan mp3 yoki wav faylni tanlang.", "Ҳозир билдиришнома оҳанги чалиняпти. Азон эшитиш учун «Танлаш» тугмаси билан mp3 ёки wav файлни танланг.", "Сейчас играет сигнал уведомления. Чтобы слышать азан, выберите mp3 или wav файл кнопкой «Выбрать»." } }
        };
    }
}
