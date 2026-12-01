using System.Collections.Generic;

namespace Hamroh.Localization
{
    public static partial class L
    {
        /// <summary>The network page and the data limit alerts.</summary>
        static Dictionary<string, string[]> NetworkTexts()
        {
            return new Dictionary<string, string[]>
            {
                { "NavNetwork", new[] { "Tarmoq", "Тармоқ", "Сеть" } },
                { "NetworkTitle", new[] { "Tarmoq", "Тармоқ", "Сеть" } },
                { "TabTraffic", new[] { "Trafik", "Трафик", "Трафик" } },
                { "TabLimit", new[] { "Limit", "Лимит", "Лимит" } },

                // Traffic tab
                { "LiveSpeed", new[] { "Hozirgi tezlik", "Ҳозирги тезлик", "Текущая скорость" } },
                { "TrafficHistory", new[] { "Trafik tarixi", "Трафик тарихи", "История трафика" } },
                { "ByDay", new[] { "30 kun", "30 кун", "30 дней" } },
                { "ByWeek", new[] { "12 hafta", "12 ҳафта", "12 недель" } },
                { "ByMonth", new[] { "12 oy", "12 ой", "12 месяцев" } },
                { "PeriodTotal", new[] { "Davr jami", "Давр жами", "Всего за период" } },
                { "Downloaded", new[] { "↓ Yuklab olingan", "↓ Юклаб олинган", "↓ Получено" } },
                { "Uploaded", new[] { "↑ Yuborilgan", "↑ Юборилган", "↑ Отправлено" } },
                { "TrafficNote", new[] { "Faqat Hamroh ishlab turgan paytdagi trafik hisoblanadi.", "Фақат Hamroh ишлаб турган пайтдаги трафик ҳисобланади.", "Учитывается только трафик за время работы Hamroh." } },

                // Limit tab
                { "LimitLabel", new[] { "Oylik paket (GB), 0 — limitsiz", "Ойлик пакет (GB), 0 — лимитсиз", "Пакет на месяц (ГБ), 0 — без лимита" } },
                { "LimitStartLabel", new[] { "Hisob boshlanadigan kun", "Ҳисоб бошланадиган кун", "День начала расчётного периода" } },
                { "LimitAlertsLabel", new[] { "80% va 100% bo'lganda ogohlantirish", "80% ва 100% бўлганда огоҳлантириш", "Предупреждать при 80% и 100%" } },
                { "LimitOff", new[] { "Limit o'rnatilmagan. Paket hajmini kiriting.", "Лимит ўрнатилмаган. Пакет ҳажмини киритинг.", "Лимит не задан. Введите объём пакета." } },
                { "LimitUsed", new[] { "Ishlatildi: {0} / {1} ({2}%)", "Ишлатилди: {0} / {1} ({2}%)", "Использовано: {0} из {1} ({2}%)" } },
                { "LimitLeft", new[] { "Qoldi: {0}", "Қолди: {0}", "Осталось: {0}" } },
                { "LimitOver", new[] { "Limitdan oshdi: {0}", "Лимитдан ошди: {0}", "Превышение: {0}" } },
                { "LimitPeriod", new[] { "Davr: {0} – {1}. Qolgan kunlar: {2}", "Давр: {0} – {1}. Қолган кунлар: {2}", "Период: {0} – {1}. Осталось дней: {2}" } },
                { "LimitForecast", new[] { "Shu sur'atda davr oxirigacha: taxminan {0}", "Шу суръатда давр охиригача: тахминан {0}", "При таком расходе к концу периода: около {0}" } },

                // Notifications
                { "LimitWarningTitle", new[] { "Trafik paketining 80% ishlatildi", "Трафик пакетининг 80% ишлатилди", "Использовано 80% пакета трафика" } },
                { "LimitReachedTitle", new[] { "Trafik paketi tugadi", "Трафик пакети тугади", "Пакет трафика израсходован" } }
            };
        }
    }
}
