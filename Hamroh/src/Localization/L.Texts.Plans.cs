using System.Collections.Generic;

namespace Hamroh.Localization
{
    public static partial class L
    {
        /// <summary>The plans page: today, reminders and tasks.</summary>
        static Dictionary<string, string[]> PlanTexts()
        {
            return new Dictionary<string, string[]>
            {
                { "NavPlans", new[] { "Rejalar", "Режалар", "Планы" } },
                { "PlansTitle", new[] { "Rejalar", "Режалар", "Планы" } },
                { "TabReminders", new[] { "Eslatmalar", "Эслатмалар", "Напоминания" } },
                { "TabTasks", new[] { "Vazifalar", "Вазифалар", "Задачи" } },
                { "PrayerTimeRow", new[] { "Namoz vaqti", "Намоз вақти", "Время намаза" } },

                // Editor
                { "NewReminder", new[] { "Yangi eslatma", "Янги эслатма", "Новое напоминание" } },
                { "EditReminder", new[] { "Eslatmani tahrirlash", "Эслатмани таҳрирлаш", "Изменить напоминание" } },
                { "ReminderName", new[] { "Nomi", "Номи", "Название" } },
                { "ReminderNote", new[] { "Izoh (ixtiyoriy)", "Изоҳ (ихтиёрий)", "Заметка (необязательно)" } },
                { "WhenLabel", new[] { "Qachon", "Қачон", "Когда" } },
                { "AtClockTime", new[] { "Aniq vaqtda", "Аниқ вақтда", "В указанное время" } },
                { "AtPrayerTime", new[] { "Namozga bog'lab", "Намозга боғлаб", "Относительно намаза" } },
                { "TimeLabel", new[] { "Vaqt (SS:DD)", "Вақт (СС:ДД)", "Время (ЧЧ:ММ)" } },
                { "PrayerLabel", new[] { "Namoz", "Намоз", "Намаз" } },
                { "OffsetAt", new[] { "vaqtida", "вақтида", "в это время" } },
                { "OffsetBefore", new[] { "{0} daqiqa oldin", "{0} дақиқа олдин", "за {0} мин." } },
                { "OffsetAfter", new[] { "{0} daqiqa keyin", "{0} дақиқа кейин", "через {0} мин." } },
                { "RepeatLabel", new[] { "Takrorlash", "Такрорлаш", "Повтор" } },
                { "RepeatOnce", new[] { "Bir marta", "Бир марта", "Один раз" } },
                { "RepeatDaily", new[] { "Har kuni", "Ҳар куни", "Каждый день" } },
                { "RepeatWeekly", new[] { "Hafta kunlari", "Ҳафта кунлари", "По дням недели" } },
                { "RepeatMonthly", new[] { "Har oy", "Ҳар ой", "Каждый месяц" } },
                { "RepeatYearly", new[] { "Har yili", "Ҳар йили", "Каждый год" } },
                { "DateLabel", new[] { "Sana yoki boshlanish kuni (KK.OO.YYYY)", "Сана ёки бошланиш куни (КК.ОО.ЙЙЙЙ)", "Дата или день начала (ДД.ММ.ГГГГ)" } },
                { "EveryMonthOn", new[] { "Har oyning {0}-kuni", "Ҳар ойнинг {0}-куни", "Каждый месяц, {0}-го числа" } },
                { "EveryYearOn", new[] { "Har yili {0}", "Ҳар йили {0}", "Каждый год {0}" } },
                { "Weekday1", new[] { "Du", "Ду", "Пн" } },
                { "Weekday2", new[] { "Se", "Се", "Вт" } },
                { "Weekday3", new[] { "Ch", "Чо", "Ср" } },
                { "Weekday4", new[] { "Pa", "Па", "Чт" } },
                { "Weekday5", new[] { "Ju", "Жу", "Пт" } },
                { "Weekday6", new[] { "Sh", "Ша", "Сб" } },
                { "Weekday7", new[] { "Ya", "Як", "Вс" } },
                { "ErrorNoTitle", new[] { "Nomini yozing.", "Номини ёзинг.", "Введите название." } },
                { "ErrorDate", new[] { "Sana noto'g'ri. Namuna: 05.02.2027", "Сана нотўғри. Намуна: 05.02.2027", "Неверная дата. Пример: 05.02.2027" } },
                { "ErrorTime", new[] { "Vaqt noto'g'ri. Namuna: 18:30", "Вақт нотўғри. Намуна: 18:30", "Неверное время. Пример: 18:30" } },
                { "ErrorNoDays", new[] { "Kamida bitta hafta kunini tanlang.", "Камида битта ҳафта кунини танланг.", "Выберите хотя бы один день недели." } },
                { "ErrorPast", new[] { "Bu vaqt o'tib ketgan.", "Бу вақт ўтиб кетган.", "Это время уже прошло." } },

                // Buttons and states
                { "AddReminder", new[] { "+ Eslatma", "+ Эслатма", "+ Напоминание" } },
                { "AddButton", new[] { "Qo'shish", "Қўшиш", "Добавить" } },
                { "SaveButton", new[] { "Saqlash", "Сақлаш", "Сохранить" } },
                { "CancelButton", new[] { "Bekor qilish", "Бекор қилиш", "Отмена" } },
                { "EditButton", new[] { "Tahrirlash", "Таҳрирлаш", "Изменить" } },
                { "DeleteButton", new[] { "O'chirish", "Ўчириш", "Удалить" } },
                { "PauseReminder", new[] { "Vaqtincha o'chirish", "Вақтинча ўчириш", "Приостановить" } },
                { "ResumeReminder", new[] { "Qayta yoqish", "Қайта ёқиш", "Включить снова" } },
                { "ReminderDone", new[] { "Bajarildi", "Бажарилди", "Выполнено" } },
                { "SnoozeFor", new[] { "+{0} daq.", "+{0} дақ.", "+{0} мин." } },
                { "StateDone", new[] { "Bajarilgan", "Бажарилган", "Выполнено" } },
                { "StateNotDone", new[] { "Bajarilmagan", "Бажарилмаган", "Не выполнено" } },
                { "StatePaused", new[] { "O'chirib qo'yilgan", "Ўчириб қўйилган", "Приостановлено" } },
                { "StateSnoozed", new[] { "{0} ga surildi", "{0} га сурилди", "Отложено до {0}" } },
                { "NextAt", new[] { "Keyingisi: {0}", "Кейингиси: {0}", "Следующее: {0}" } },
                { "SearchReminders", new[] { "Eslatmalardan qidirish", "Эслатмалардан қидириш", "Поиск напоминаний" } },
                { "RemindersEmpty", new[] { "Eslatma yo'q. «+ Eslatma» tugmasi bilan qo'shing.", "Эслатма йўқ. «+ Эслатма» тугмаси билан қўшинг.", "Напоминаний нет. Добавьте кнопкой «+ Напоминание»." } },
                { "RemindersNote", new[] { "Eslatmalar faqat Hamroh ishlab turganda (fonda ham) chiqadi. Kompyuter uyquda yoki o'chiq bo'lgan paytdagilari keyin ko'rsatiladi.", "Эслатмалар фақат Hamroh ишлаб турганда (фонда ҳам) чиқади. Компьютер уйқуда ёки ўчиқ бўлган пайтдагилари кейин кўрсатилади.", "Напоминания появляются только пока Hamroh работает (в том числе в фоне). Пропущенные во время сна или выключения компьютера показываются позже." } },
                { "ReminderMissed", new[] { "O'tkazib yuborilgan", "Ўтказиб юборилган", "Пропущено" } },
                { "MissedReminders", new[] { "O'tkazib yuborilgan eslatmalar: {0}", "Ўтказиб юборилган эслатмалар: {0}", "Пропущенных напоминаний: {0}" } },
                { "ConfirmDelete", new[] { "«{0}» o'chirilsinmi?", "«{0}» ўчирилсинми?", "Удалить «{0}»?" } },

                // Tasks
                { "NewTask", new[] { "Yangi vazifa: yozing va Enter bosing", "Янги вазифа: ёзинг ва Enter босинг", "Новая задача: введите и нажмите Enter" } },
                { "PriorityLow", new[] { "Past", "Паст", "Низкий" } },
                { "PriorityNormal", new[] { "O'rtacha", "Ўртача", "Обычный" } },
                { "PriorityHigh", new[] { "Muhim", "Муҳим", "Важный" } },
                { "ShowDone", new[] { "Bajarilganlarni ko'rsatish", "Бажарилганларни кўрсатиш", "Показывать выполненные" } },
                { "TaskReopen", new[] { "Qaytarish", "Қайтариш", "Вернуть" } },
                { "ClearDone", new[] { "Bajarilganlarni o'chirish", "Бажарилганларни ўчириш", "Удалить выполненные" } },
                { "ConfirmClearDone", new[] { "Barcha bajarilgan vazifalar o'chirilsinmi?", "Барча бажарилган вазифалар ўчирилсинми?", "Удалить все выполненные задачи?" } },
                { "DoneOn", new[] { "Bajarildi: {0}", "Бажарилди: {0}", "Выполнено: {0}" } },
                { "TasksLeft", new[] { "Qolgan vazifalar: {0}", "Қолган вазифалар: {0}", "Осталось задач: {0}" } },
                { "TasksEmpty", new[] { "Vazifa yo'q.", "Вазифа йўқ.", "Задач нет." } }
            };
        }
    }
}
