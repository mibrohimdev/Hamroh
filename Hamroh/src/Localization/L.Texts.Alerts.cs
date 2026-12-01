using System.Collections.Generic;

namespace Hamroh.Localization
{
    public static partial class L
    {
        /// <summary>Tray menu, widget menu and notifications.</summary>
        static Dictionary<string, string[]> AlertTexts()
        {
            return new Dictionary<string, string[]>
            {
                // Tray and widget menu
                { "Open", new[] { "Ochish", "Очиш", "Открыть" } },
                { "ToggleWidget", new[] { "Vidjetni ko'rsatish / yashirish", "Виджетни кўрсатиш / яшириш", "Показать / скрыть виджет" } },
                { "HideWidget", new[] { "Vidjetni yashirish", "Виджетни яшириш", "Скрыть виджет" } },
                { "ResetPosition", new[] { "Joyini tiklash", "Жойини тиклаш", "Вернуть на место" } },
                { "StopAzan", new[] { "Azonni to'xtatish", "Азонни тўхтатиш", "Остановить азан" } },
                { "Exit", new[] { "Chiqish", "Чиқиш", "Выход" } },
                { "TrayLeft", new[] { "{0} qoldi", "{0} қолди", "осталось {0}" } },

                // Shown when the app is started while its former version is still running
                { "LegacyRunning", new[] { "Eski «Namoz Monitor» ishlab turibdi. Undan chiqing (tray menyusi → Chiqish), keyin Hamrohni qayta oching.", "Эски «Namoz Monitor» ишлаб турибди. Ундан чиқинг (трей менюси → Чиқиш), кейин Hamroh дастурини қайта очинг.", "Работает старая версия «Namoz Monitor». Закройте её (меню в трее → Выход) и снова запустите Hamroh." } },

                // Notifications
                { "ReminderTitle", new[] { "{0} namoziga {1} daqiqa qoldi", "{0} намозига {1} дақиқа қолди", "{0}: намаз через {1} мин." } },
                { "ReminderBody", new[] { "Vaqti: {0}", "Вақти: {0}", "Время: {0}" } },
                { "PrayerTitle", new[] { "{0} vaqti kirdi", "{0} вақти кирди", "{0}: время намаза наступило" } },
                { "TestBody", new[] { "Bildirishnomalar ishlayapti.", "Билдиришномалар ишлаяпти.", "Уведомления работают." } },
                { "AzanFailed", new[] { "Azon faylini chalib bo'lmadi", "Азон файлини чалиб бўлмади", "Не удалось воспроизвести файл азана" } },
                { "HintTitle", new[] { "Hamroh fonda ishlayapti", "Hamroh фонда ишлаяпти", "Hamroh работает в фоне" } },
                { "HintBody", new[] { "Ochish uchun vidjet yoki tray belgisini bosing.", "Очиш учун виджет ёки трей белгисини босинг.", "Чтобы открыть, нажмите на виджет или значок в трее." } },
                { "HighLoad", new[] { "Tizim yuklamasi yuqori", "Тизим юкламаси юқори", "Высокая нагрузка на систему" } },
                { "NoAzanTitle", new[] { "Azon fayli tanlanmagan", "Азон файли танланмаган", "Файл азана не выбран" } },
                { "NoAzanBody", new[] { "Hozir bildirishnoma ohangi chalinyapti. Azon eshitish uchun «Tanlash» tugmasi bilan mp3 yoki wav faylni tanlang.", "Ҳозир билдиришнома оҳанги чалиняпти. Азон эшитиш учун «Танлаш» тугмаси билан mp3 ёки wav файлни танланг.", "Сейчас играет сигнал уведомления. Чтобы слышать азан, выберите mp3 или wav файл кнопкой «Выбрать»." } }
            };
        }
    }
}
