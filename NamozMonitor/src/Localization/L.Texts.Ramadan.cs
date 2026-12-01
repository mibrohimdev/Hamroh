using System.Collections.Generic;

namespace NamozMonitor.Localization
{
    public static partial class L
    {
        /// <summary>Ramadan mode and the Hijri date.</summary>
        static Dictionary<string, string[]> RamadanTexts()
        {
            return new Dictionary<string, string[]>
            {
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
            };
        }
    }
}
