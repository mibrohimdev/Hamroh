using System.Collections.Generic;

namespace NamozMonitor.Localization
{
    /// <summary>Proper names: prayers, Hijri months and cities.</summary>
    public static partial class L
    {
        // Order of rows follows Codes
        static readonly string[][] PrayerNames =
        {
            new[] { "Bomdod", "Quyosh", "Peshin", "Asr", "Shom", "Xufton" },
            new[] { "Бомдод", "Қуёш", "Пешин", "Аср", "Шом", "Хуфтон" },
            new[] { "Фаджр", "Восход", "Зухр", "Аср", "Магриб", "Иша" }
        };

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
    }
}
