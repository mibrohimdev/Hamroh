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
                { "TabConnections", new[] { "Ulanishlar", "Уланишлар", "Подключения" } },
                { "TabHistory", new[] { "Tarix", "Тарих", "История" } },

                // History tab and the new-program alert
                { "HistoryEnabled", new[] { "Internet ulanishlari tarixini saqlash", "Интернет уланишлари тарихини сақлаш", "Сохранять историю интернет-подключений" } },
                { "HistoryKeep", new[] { "Saqlash muddati", "Сақлаш муддати", "Срок хранения" } },
                { "DaysCount", new[] { "{0} kun", "{0} кун", "{0} дней" } },
                { "NewProgramAlerts", new[] { "Yangi dastur internetga ulansa ogohlantirish", "Янги дастур интернетга уланса огоҳлантириш", "Предупреждать о новой программе в интернете" } },
                { "HistoryNote", new[] { "Tarix faqat shu kompyuterda saqlanadi va mahalliy tarmoq yozilmaydi. Ro'yxat har 5 soniyada o'qiladi, shuning uchun qisqa ulanishlar tushib qolishi mumkin. Ogohlantirish birinchi marta yoqilganda ulangan dasturlar «tanish» deb olinadi.", "Тарих фақат шу компьютерда сақланади ва маҳаллий тармоқ ёзилмайди. Рўйхат ҳар 5 сонияда ўқилади, шунинг учун қисқа уланишлар тушиб қолиши мумкин. Огоҳлантириш биринчи марта ёқилганда уланган дастурлар «таниш» деб олинади.", "История хранится только на этом компьютере, локальная сеть не записывается. Список читается каждые 5 секунд, поэтому короткие соединения могут не попасть в него. При первом включении предупреждений уже подключённые программы считаются знакомыми." } },
                { "StartCounting", new[] { "Hajmni sanash", "Ҳажмни санаш", "Считать объём" } },
                { "StopCounting", new[] { "Sanashni to'xtatish", "Санашни тўхтатиш", "Остановить подсчёт" } },
                { "CountingOff", new[] { "Yuborilgan va olingan hajm sanalmayapti. Sanash uchun tarix yoqilgan bo'lishi kerak; Windows administrator ruxsatini so'raydi.", "Юборилган ва олинган ҳажм саналмаяпти. Санаш учун тарих ёқилган бўлиши керак; Windows администратор рухсатини сўрайди.", "Объём отправленных и полученных данных не считается. Нужна включённая история; Windows запросит права администратора." } },
                { "CountingOn", new[] { "TCP ulanishlar hajmi sanalmoqda (Hamroh yopilguncha). UDP va juda qisqa ulanishlar kirmaydi.", "TCP уланишлар ҳажми саналмоқда (Hamroh ёпилгунча). UDP ва жуда қисқа уланишлар кирмайди.", "Считается объём TCP-подключений (до закрытия Hamroh). UDP и очень короткие соединения не входят." } },
                { "ClearHistory", new[] { "Tarixni tozalash", "Тарихни тозалаш", "Очистить историю" } },
                { "ConfirmClearHistory", new[] { "Ulanishlar tarixi butunlay o'chirilsinmi? Uni qaytarib bo'lmaydi.", "Уланишлар тарихи бутунлай ўчирилсинми? Уни қайтариб бўлмайди.", "Полностью удалить историю подключений? Восстановить её нельзя." } },
                { "HistoryEmpty", new[] { "Yozuv yo'q.", "Ёзув йўқ.", "Записей нет." } },
                { "HistoryShown", new[] { "Ko'rsatilgan: {0} / {1}. Qolganini qidiruv bilan toping.", "Кўрсатилган: {0} / {1}. Қолганини қидирув билан топинг.", "Показано: {0} из {1}. Остальное найдите поиском." } },
                { "LocalPort", new[] { "bizning port {0}", "бизнинг порт {0}", "наш порт {0}" } },
                { "NewProgramTitle", new[] { "Yangi dastur internetga ulandi", "Янги дастур интернетга уланди", "Новая программа вышла в интернет" } },
                { "AndMore", new[] { "va yana {0} ta", "ва яна {0} та", "и ещё {0}" } },
                { "TabBlocked", new[] { "Bloklanganlar", "Блокланганлар", "Блокировки" } },
                { "Trust", new[] { "Ishonchli", "Ишончли", "Доверять" } },
                { "Untrust", new[] { "Ishonchdan olish", "Ишончдан олиш", "Не доверять" } },
                { "TrustedMark", new[] { "ishonchli", "ишончли", "доверенная" } },
                { "HideTrusted", new[] { "Ishonchli dasturlarni yashirish", "Ишончли дастурларни яшириш", "Скрыть доверенные программы" } },
                { "BlockedOn", new[] { "qo'shilgan {0}", "қўшилган {0}", "добавлено {0}" } },
                { "ContactNone", new[] { "Tarixda ulanish topilmadi.", "Тарихда уланиш топилмади.", "В истории подключений нет." } },
                { "ContactPorts", new[] { "port {0}", "порт {0}", "порт {0}" } },
                { "ContactAddresses", new[] { "{0} ta manzil", "{0} та манзил", "адресов: {0}" } },
                { "ContactAfter", new[] { "Blokdan keyin ham ulanishlar jadvalida ko'ringan ({0}). Bu ma'lumot o'tganini anglatmaydi.", "Блокдан кейин ҳам уланишлар жадвалида кўринган ({0}). Бу маълумот ўтганини англатмайди.", "Замечено в таблице подключений и после блокировки ({0}). Это не значит, что данные прошли." } },
                { "ContactNote", new[] { "Dasturlar va vaqtlar ulanishlar tarixidan olinadi. Yuborilgan ma'lumotning mazmuni yozilmaydi, hajmi esa faqat «Hajmni sanash» yoqilganda sanaladi. Tarix o'chiq bo'lgan payt, UDP va juda qisqa ulanishlar unda yo'q.", "Дастурлар ва вақтлар уланишлар тарихидан олинади. Юборилган маълумотнинг мазмуни ёзилмайди, ҳажми эса фақат «Ҳажмни санаш» ёқилганда саналади. Тарих ўчиқ бўлган пайт, UDP ва жуда қисқа уланишлар унда йўқ.", "Программы и время берутся из истории подключений. Содержимое данных не записывается, а объём считается, только пока включён подсчёт. В ней нет UDP, очень коротких соединений и времени, когда история была выключена." } },

                // Blocking
                { "BlockDirectionLabel", new[] { "Yo'nalish", "Йўналиш", "Направление" } },
                { "DirectionBoth", new[] { "Ikkala yo'nalish", "Иккала йўналиш", "Оба направления" } },
                { "DirectionOut", new[] { "Faqat chiquvchi", "Фақат чиқувчи", "Только исходящие" } },
                { "DirectionIn", new[] { "Faqat kiruvchi", "Фақат кирувчи", "Только входящие" } },
                { "BlockIp", new[] { "IP bloklash", "IP блоклаш", "Блокировать IP" } },
                { "BlockProgram", new[] { "Dasturni bloklash", "Дастурни блоклаш", "Блокировать программу" } },
                { "KindIp", new[] { "IP manzil", "IP манзил", "IP-адрес" } },
                { "KindProgram", new[] { "Dastur", "Дастур", "Программа" } },
                { "Unblock", new[] { "Blokdan chiqarish", "Блокдан чиқариш", "Разблокировать" } },
                { "UnblockAll", new[] { "Hammasini ochish", "Ҳаммасини очиш", "Разблокировать всё" } },
                { "Reload", new[] { "Yangilash", "Янгилаш", "Обновить" } },
                { "BlockedEmpty", new[] { "Hech narsa bloklanmagan. Bloklash uchun «Ulanishlar» tabida qatorni tanlang.", "Ҳеч нарса блокланмаган. Блоклаш учун «Уланишлар» табида қаторни танланг.", "Ничего не заблокировано. Чтобы заблокировать, выберите строку на вкладке «Подключения»." } },
                { "BlockedUnreadable", new[] { "Windows Firewall qoidalarini o'qib bo'lmadi.", "Windows Firewall қоидаларини ўқиб бўлмади.", "Не удалось прочитать правила брандмауэра Windows." } },
                { "FirewallOff", new[] { "Windows Firewall joriy tarmoq uchun o'chirilgan: bloklar ishlamaydi.", "Windows Firewall жорий тармоқ учун ўчирилган: блоклар ишламайди.", "Брандмауэр Windows выключен для текущей сети: блокировки не действуют." } },
                { "BlockedNote", new[] { "Bloklar Windows Firewall qoidalari bo'lib, Hamroh yopilsa ham ishlaydi. Dasturni o'chirishdan oldin hammasini oching. O'zgartirishda Windows administrator ruxsatini so'raydi. Boshqa antivirus firewall'i bu qoidalarni hisobga olmasligi mumkin.", "Блоклар Windows Firewall қоидалари бўлиб, Hamroh ёпилса ҳам ишлайди. Дастурни ўчиришдан олдин ҳаммасини очинг. Ўзгартиришда Windows администратор рухсатини сўрайди. Бошқа антивирус firewall'и бу қоидаларни ҳисобга олмаслиги мумкин.", "Блокировки — это правила брандмауэра Windows, они действуют и после закрытия Hamroh. Перед удалением программы разблокируйте всё. Для изменений Windows запрашивает права администратора. Брандмауэр стороннего антивируса может не учитывать эти правила." } },
                { "ConfirmBlockIp", new[] { "{0} manzili bloklansinmi?\n\nBitta IP orqasida ko'p sayt va xizmat bo'lishi mumkin, ular ham ishlamay qoladi.", "{0} манзили блоклансинми?\n\nБитта IP орқасида кўп сайт ва хизмат бўлиши мумкин, улар ҳам ишламай қолади.", "Заблокировать адрес {0}?\n\nЗа одним IP может быть много сайтов и служб — они тоже перестанут работать." } },
                { "ConfirmBlockProgram", new[] { "Dastur bloklansinmi?\n\n{0}", "Дастур блоклансинми?\n\n{0}", "Заблокировать программу?\n\n{0}" } },
                { "ConfirmLocalAddress", new[] { "Diqqat: bu mahalliy tarmoqdagi qurilma (masalan, printer yoki boshqa kompyuter).", "Диққат: бу маҳаллий тармоқдаги қурилма (масалан, принтер ёки бошқа компьютер).", "Внимание: это устройство в локальной сети (например, принтер или другой компьютер)." } },
                { "ConfirmUnblockAll", new[] { "Hamroh yaratgan barcha bloklar olib tashlansinmi?", "Hamroh яратган барча блоклар олиб ташлансинми?", "Удалить все блокировки, созданные Hamroh?" } },
                { "RefusalInvalid", new[] { "Bu manzil yoki dastur yo'li yaroqsiz.", "Бу манзил ёки дастур йўли яроқсиз.", "Недопустимый адрес или путь к программе." } },
                { "RefusalOwnOrSpecialAddress", new[] { "Bu kompyuterning o'z manzili yoki ko'p qurilma uchun umumiy manzil. U bloklanmaydi.", "Бу компьютернинг ўз манзили ёки кўп қурилма учун умумий манзил. У блокланмайди.", "Это адрес самого компьютера или общий адрес многих устройств. Он не блокируется." } },
                { "RefusalNetworkService", new[] { "Bu router, DNS yoki DHCP server. Bloklansa internet ishlamay qoladi.", "Бу роутер, DNS ёки DHCP сервер. Блокланса интернет ишламай қолади.", "Это маршрутизатор, DNS- или DHCP-сервер. Без него пропадёт интернет." } },
                { "RefusalSystemProgram", new[] { "Bu Windows dasturi. Uni bloklash tizimni buzishi mumkin.", "Бу Windows дастури. Уни блоклаш тизимни бузиши мумкин.", "Это программа Windows. Её блокировка может нарушить работу системы." } },
                { "RefusalOwnProgram", new[] { "Hamrohning o'zi bloklanmaydi.", "Hamroh дастурининг ўзи блокланмайди.", "Сам Hamroh не блокируется." } },
                { "HelperMissing", new[] { "Hamroh.Firewall.exe topilmadi. U Hamroh.exe bilan bir papkada bo'lishi kerak.", "Hamroh.Firewall.exe топилмади. У Hamroh.exe билан бир папкада бўлиши керак.", "Не найден Hamroh.Firewall.exe. Он должен лежать рядом с Hamroh.exe." } },
                { "HelperFailed", new[] { "Windows Firewall'ni o'zgartirib bo'lmadi.", "Windows Firewall'ни ўзгартириб бўлмади.", "Не удалось изменить брандмауэр Windows." } },

                // Connections tab
                { "ViewInternet", new[] { "Internet", "Интернет", "Интернет" } },
                { "ViewLocal", new[] { "Mahalliy", "Маҳаллий", "Локальные" } },
                { "ViewOpenPorts", new[] { "Ochiq portlar", "Очиқ портлар", "Открытые порты" } },
                { "ViewAll", new[] { "Hammasi", "Ҳаммаси", "Все" } },
                { "SearchHint", new[] { "Qidiruv: dastur, IP manzil yoki domen", "Қидирув: дастур, IP манзил ёки домен", "Поиск: программа, IP-адрес или домен" } },
                { "PauseList", new[] { "Ro'yxatni to'xtatib turish", "Рўйхатни тўхтатиб туриш", "Приостановить обновление списка" } },
                { "ConnectionsLoading", new[] { "O'qilmoqda…", "Ўқилмоқда…", "Загрузка…" } },
                { "ConnectionCount", new[] { "Soni: {0}", "Сони: {0}", "Количество: {0}" } },
                { "FirstSeen", new[] { "ko'rildi {0}", "кўрилди {0}", "замечено в {0}" } },
                { "CopyAddress", new[] { "IP nusxalash", "IP нусхалаш", "Копировать IP" } },
                { "OpenFileFolder", new[] { "Fayl joyini ochish", "Файл жойини очиш", "Открыть папку файла" } },
                { "DirectionIncoming", new[] { "kiruvchi", "кирувчи", "входящее" } },
                { "DirectionOutgoing", new[] { "chiquvchi", "чиқувчи", "исходящее" } },
                { "DirectionIncomingGuess", new[] { "kiruvchi (taxminan)", "кирувчи (тахминан)", "входящее (вероятно)" } },
                { "DirectionOutgoingGuess", new[] { "chiquvchi (taxminan)", "чиқувчи (тахминан)", "исходящее (вероятно)" } },
                { "StateEstablished", new[] { "Ulangan", "Уланган", "Установлено" } },
                { "StateConnecting", new[] { "Ulanmoqda", "Уланмоқда", "Подключение" } },
                { "StateClosing", new[] { "Yopilmoqda", "Ёпилмоқда", "Закрытие" } },
                { "StateListening", new[] { "Kutmoqda", "Кутмоқда", "Ожидает" } },
                { "StateUdp", new[] { "UDP port", "UDP порт", "Порт UDP" } },
                { "ConnectionsNote", new[] { "Ro'yxat to'liq emas: UDP (masalan, brauzerlardagi QUIC) uchun masofadagi manzil ko'rinmaydi, juda qisqa ulanishlar tushib qolishi mumkin. VPN yoki proksi yoqilgan bo'lsa, ularning manzili ko'rinishi mumkin. Domen Windows DNS keshidan olinadi va noaniq bo'lishi mumkin. Yuborilayotgan ma'lumot mazmuni o'qilmaydi.", "Рўйхат тўлиқ эмас: UDP (масалан, браузерлардаги QUIC) учун масофадаги манзил кўринмайди, жуда қисқа уланишлар тушиб қолиши мумкин. VPN ёки прокси ёқилган бўлса, уларнинг манзили кўриниши мумкин. Домен Windows DNS кешидан олинади ва ноаниқ бўлиши мумкин. Юборилаётган маълумот мазмуни ўқилмайди.", "Список неполный: для UDP (например, QUIC в браузерах) удалённый адрес не виден, а очень короткие соединения могут не попасть в список. С VPN или прокси может отображаться их адрес. Домен берётся из DNS-кэша Windows и может быть неточным. Содержимое передаваемых данных не читается." } },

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
