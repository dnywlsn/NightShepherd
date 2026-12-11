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
        current = index;
        PlayerPrefs.SetInt("language", index);
        if (OnChanged != null) OnChanged();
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
