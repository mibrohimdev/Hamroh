using System.Collections.Generic;

namespace Hamroh.Localization
{
    public static partial class L
    {
        /// <summary>The prayer page: timetables and important dates.</summary>
        static Dictionary<string, string[]> TimetableTexts()
        {
            return new Dictionary<string, string[]>
            {
                { "NavPrayers", new[] { "Namoz", "Намоз", "Намаз" } },
                { "PrayersTitle", new[] { "Namoz taqvimi", "Намоз тақвими", "Календарь намаза" } },
                { "TabMonth", new[] { "Oylik taqvim", "Ойлик тақвим", "Месяц" } },
                { "TabRamadan", new[] { "Ramazon", "Рамазон", "Рамадан" } },
                { "TabDates", new[] { "Muhim sanalar", "Муҳим саналар", "Важные даты" } },
                { "PreviousMonth", new[] { "Oldingi oy", "Олдинги ой", "Предыдущий месяц" } },
                { "NextMonth", new[] { "Keyingi oy", "Кейинги ой", "Следующий месяц" } },
                { "DateColumn", new[] { "Sana", "Сана", "Дата" } },
                { "HijriColumn", new[] { "Hijriy", "Ҳижрий", "По хиджре" } },
                { "AddDayReminder", new[] { "+ Shu kunga eslatma", "+ Шу кунга эслатма", "+ Напоминание на этот день" } },
                { "RamadanDayColumn", new[] { "Ro'za kuni", "Рўза куни", "День поста" } },
                { "RamadanPeriod", new[] { "Ramazon {0}: {1} – {2}", "Рамазон {0}: {1} – {2}", "Рамадан {0}: {1} – {2}" } },
                { "RamadanStartsIn", new[] { "Boshlanishiga {0} kun qoldi (taxminan)", "Бошланишига {0} кун қолди (тахминан)", "До начала {0} дн. (ориентировочно)" } },
                { "RamadanToday", new[] { "Bugun Ramazonning {0}-kuni", "Бугун Рамазоннинг {0}-куни", "Сегодня {0}-й день Рамадана" } },
                { "RamadanNote", new[] { "Saharlik Bomdod vaqtida tugaydi, iftor Shom vaqtida. Vaqtlar tanlangan shahar va sizning tuzatishlaringiz bo'yicha hisoblanadi. Ramazon boshlanishi va tugashi rasmiy e'londan farq qilishi mumkin: sozlamada hijriy sanani tuzating.", "Саҳарлик Бомдод вақтида тугайди, ифтор Шом вақтида. Вақтлар танланган шаҳар ва сизнинг тузатишларингиз бўйича ҳисобланади. Рамазон бошланиши ва тугаши расмий эълондан фарқ қилиши мумкин: созламада ҳижрий санани тузатинг.", "Сухур заканчивается в Фаджр, ифтар — в Магриб. Время рассчитано для выбранного города с вашими поправками. Начало и конец Рамадана могут отличаться от официально объявленных: поправьте дату хиджры в настройках." } },
                { "HijriNote", new[] { "Sanalar Umm al-Quro taqvimi bo'yicha. Rasmiy e'lon qilingan sana farq qilishi mumkin.", "Саналар Умм ал-Қуро тақвими бўйича. Расмий эълон қилинган сана фарқ қилиши мумкин.", "Даты по календарю Умм аль-Кура. Официально объявленные даты могут отличаться." } },
                { "DaysLeft", new[] { "{0} kun qoldi", "{0} кун қолди", "осталось {0} дн." } },
                { "DayHijriNewYear", new[] { "Hijriy yangi yil", "Ҳижрий янги йил", "Новый год по хиджре" } },
                { "DayAshura", new[] { "Ashuro kuni", "Ашуро куни", "День Ашура" } },
                { "DayRamadanStart", new[] { "Ramazonning birinchi kuni", "Рамазоннинг биринчи куни", "Первый день Рамадана" } },
                { "DayEidAlFitr", new[] { "Ramazon hayiti", "Рамазон ҳайити", "Ураза-байрам" } },
                { "DayArafah", new[] { "Arafa kuni", "Арафа куни", "День Арафа" } },
                { "DayEidAlAdha", new[] { "Qurbon hayiti", "Қурбон ҳайити", "Курбан-байрам" } },
                { "Month1", new[] { "Yanvar", "Январ", "Январь" } },
                { "Month2", new[] { "Fevral", "Феврал", "Февраль" } },
                { "Month3", new[] { "Mart", "Март", "Март" } },
                { "Month4", new[] { "Aprel", "Апрел", "Апрель" } },
                { "Month5", new[] { "May", "Май", "Май" } },
                { "Month6", new[] { "Iyun", "Июн", "Июнь" } },
                { "Month7", new[] { "Iyul", "Июл", "Июль" } },
                { "Month8", new[] { "Avgust", "Август", "Август" } },
                { "Month9", new[] { "Sentabr", "Сентябр", "Сентябрь" } },
                { "Month10", new[] { "Oktabr", "Октябр", "Октябрь" } },
                { "Month11", new[] { "Noyabr", "Ноябр", "Ноябрь" } },
                { "Month12", new[] { "Dekabr", "Декабр", "Декабрь" } }
            };
        }
    }
}
