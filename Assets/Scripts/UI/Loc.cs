using UnityEngine;
using System.Collections.Generic;

// Very simple translations: English, Russian, Kazakh.
// Loc.Get("play") gives the text in the current language.
public static class Loc
{
    // order in every array below: 0 = English, 1 = Russian, 2 = Kazakh
    static Dictionary<string, string[]> table = new Dictionary<string, string[]>()
    {
        { "play",        new string[] { "Play", "Играть", "Ойнау" } },
        { "quit",        new string[] { "Quit", "Выйти", "Шығу" } },
        { "restart",     new string[] { "Restart", "Заново", "Қайта бастау" } },
        { "menu",        new string[] { "Menu", "Меню", "Мәзір" } },
        { "dawn_in",     new string[] { "Dawn in: ", "До рассвета: ", "Таңға дейін: " } },
        { "sec",         new string[] { " s", " с", " сек" } },
        { "sheep",       new string[] { "Sheep: ", "Овцы: ", "Қойлар: " } },
        { "lantern_oil", new string[] { "Lantern oil", "Масло фонаря", "Шам майы" } },
        { "win",         new string[] { "Dawn! You saved the flock", "Рассвет! Стадо спасено", "Таң атты! Отар аман" } },
        { "lose",        new string[] { "The flock is lost", "Стадо потеряно", "Отар жоғалды" } },
        { "watch_ad",    new string[] { "Watch ad: refill oil", "Реклама: масло", "Жарнама: май" } },
        { "next_level",  new string[] { "Next level", "Следующий уровень", "Келесі деңгей" } },
        { "sound_on",    new string[] { "Sound: on", "Звук: вкл", "Дыбыс: қосулы" } },
        { "sound_off",   new string[] { "Sound: off", "Звук: выкл", "Дыбыс: өшірулі" } },
        { "hint",        new string[] {
            "Touch the screen and drag to walk.\nKeep the sheep inside the lantern light.\nWolves and foxes fear light, but the oil runs out - pick up oil cans!\nFlash button scares all wolves!",
            "Води пальцем по экрану, чтобы идти.\nДержи овец в свете фонаря.\nВолки и лисы боятся света, но масло кончается - собирай канистры!\nКнопка вспышки отпугивает всех волков!",
            "Жүру үшін экранды сүйреңіз.\nҚойларды шам жарығында ұстаңыз.\nҚасқыр мен түлкі жарықтан қорқады, бірақ май таусылады - канистраларды жинаңыз!\nЖарқыл батырмасы барлық қасқырды үркітеді!" } },
        { "flash",       new string[] { "Flash", "Вспышка", "Жарқыл" } },
        { "best", new string[] { "Best", "Рекорд", "Рекорд" } },
        { "stars", new string[] { "Stars", "Звёзды", "Жұлдыздар" } },
        { "progress", new string[] { "Progress", "Прогресс", "Ілгерілеу" } },
        { "levels", new string[] { "Levels", "Уровни", "Деңгейлер" } },
        { "level", new string[] { "Level", "Уровень", "Деңгей" } },
        { "locked", new string[] { "Locked", "Закрыто", "Құлыптаулы" } },
        { "reset", new string[] { "Reset", "Сбросить", "Қалпына келтіру" } },
        { "back", new string[] { "Back", "Назад", "Артқа" } },
        { "select_level", new string[] { "Select Level", "Выбор уровня", "Деңгейді таңдау" } },
        { "reset_confirm", new string[] { "Reset all progress?", "Сбросить весь прогресс?", "Барлық прогресті өшіру керек пе?" } },
        { "yes", new string[] { "Yes", "Да", "Иә" } },
        { "no", new string[] { "No", "Нет", "Жоқ" } },
        { "lang_name",   new string[] { "English", "Русский", "Қазақша" } }
    };

    static int current = -1;

    // called when the language changes, so texts can refresh
    public static System.Action OnChanged;

    public static int Current
    {
        get
        {
            if (current < 0) current = PlayerPrefs.GetInt("language", 0);
            return current;
        }
    }

   public static void SetLanguage(int index)
{
    current = Mathf.Clamp(index, 0, 2);
    PlayerPrefs.SetInt("language", current);
    PlayerPrefs.Save();

    if (OnChanged != null)
        OnChanged();
}

    public static void Next()
    {
        SetLanguage((Current + 1) % 3);
    }

    public static string Get(string key)
    {
        if (!table.ContainsKey(key)) return key;   // shows the key if we forgot to add it
        return table[key][Current];
    }
}
