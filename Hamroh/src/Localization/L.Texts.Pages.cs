using System.Collections.Generic;

namespace Hamroh.Localization
{
    public static partial class L
    {
        /// <summary>Navigation, home page and system page.</summary>
        static Dictionary<string, string[]> PageTexts()
        {
            return new Dictionary<string, string[]>
            {
                // Menu and pages
                { "NavHome", new[] { "Asosiy", "Асосий", "Главная" } },
                { "NavSystem", new[] { "Tizim", "Тизим", "Система" } },
                { "NavSettings", new[] { "Sozlamalar", "Созламалар", "Настройки" } },

                // Home page
                { "BetweenPrayers", new[] { "Namoz oralig'i", "Намоз оралиғи", "Между намазами" } },
                { "CurrentPrayer", new[] { "Hozir {0} vaqti", "Ҳозир {0} вақти", "Сейчас время: {0}" } },
                { "UntilPrayer", new[] { "{0}gacha", "{0}гача", "далее: {0}" } },
                { "TileNow", new[] { "Hozir", "Ҳозир", "Сейчас" } },
                { "TileNext", new[] { "Keyingi", "Кейинги", "Далее" } },
                { "Elapsed", new[] { "{0}% o'tdi", "{0}% ўтди", "прошло {0}%" } },
                { "Cores", new[] { "{0} yadro", "{0} ядро", "Ядер: {0}" } },
                { "Internet", new[] { "Internet", "Интернет", "Интернет" } },
                { "Online", new[] { "Ulangan", "Уланган", "Подключено" } },
                { "Offline", new[] { "Tarmoq yo'q", "Тармоқ йўқ", "Нет сети" } },
                { "Today", new[] { "Bugun", "Бугун", "Сегодня" } },
                { "ThisMonth", new[] { "Shu oy", "Шу ой", "За месяц" } },

                // System page
                { "SystemTitle", new[] { "Tizim — oxirgi 60 soniya", "Тизим — охирги 60 сония", "Система — последние 60 секунд" } },
                { "TabIndicators", new[] { "Ko'rsatkichlar", "Кўрсаткичлар", "Показатели" } },
                { "HomePlans", new[] { "Bugun: {0} ta eslatma · {1} ta vazifa", "Бугун: {0} та эслатма · {1} та вазифа", "Сегодня напоминаний: {0} · задач: {1}" } },
                { "HomeNothing", new[] { "Bugunga boshqa eslatma yo'q.", "Бугунга бошқа эслатма йўқ.", "На сегодня напоминаний больше нет." } },
                { "HomeLimit", new[] { "Paket: {0}% ishlatildi", "Пакет: {0}% ишлатилди", "Пакет: израсходовано {0}%" } },
                { "Programs", new[] { "Dasturlar", "Дастурлар", "Программы" } },
                { "SortRam", new[] { "RAM bo'yicha", "RAM бўйича", "По RAM" } },
                { "SortCpu", new[] { "CPU bo'yicha", "CPU бўйича", "По CPU" } },
                { "ProcessName", new[] { "Nomi", "Номи", "Название" } },
                { "Processor", new[] { "Protsessor (CPU)", "Процессор (CPU)", "Процессор (CPU)" } },
                { "Memory", new[] { "Xotira (RAM)", "Хотира (RAM)", "Память (RAM)" } },
                { "Peak", new[] { "Eng yuqori", "Энг юқори", "Пик" } },
            };
        }
    }
}
