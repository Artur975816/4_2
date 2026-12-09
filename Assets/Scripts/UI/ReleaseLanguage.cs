using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Small, offline UI translation table. 0 = English, 1 = Russian, 2 = Kazakh.</summary>
public static class ReleaseLanguage
{
    public static event Action Changed;
    static TMP_FontAsset tmpFont;
    static Font font;
    static readonly Dictionary<string, string[]> Strings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PLAY"] = new[] {"ИГРАТЬ", "ОЙНАУ"},
        ["SETTINGS"] = new[] {"НАСТРОЙКИ", "БАПТАУЛАР"},
        ["QUIT"] = new[] {"ВЫЙТИ", "ШЫҒУ"},
        ["2D PLATFORM ADVENTURE"] = new[] {"2D-ПЛАТФОРМЕР", "2D ПЛАТФОРМЕР"},
        ["Touch: stick = move  |  JUMP  |  FIRE"] = new[] {"Стик: движение  |  ПРЫЖОК  |  ОГОНЬ", "Стик: қозғалу  |  СЕКІРУ  |  АТУ"},
        ["SELECT LEVEL"] = new[] {"ВЫБОР УРОВНЯ", "ДЕҢГЕЙ ТАҢДАУ"},
        ["MAIN MENU"] = new[] {"ГЛАВНОЕ МЕНЮ", "БАСТЫ МӘЗІР"},
        ["Collect the coins, open the portal, and continue"] = new[] {"Собери монеты и открой портал", "Тиындарды жинап, порталды аш"},
        ["1 - FOREST TRAIL"] = new[] {"1 — ЛЕСНАЯ ТРОПА", "1 — ОРМАН СОҚПАҒЫ"},
        ["2 - MOON TEMPLE RUINS"] = new[] {"2 — РУИНЫ ХРАМА", "2 — АЙ ҒИБАДАТХАНАСЫ"},
        ["3 - LUNAR WARDEN"] = new[] {"3 — ЛУННЫЙ СТРАЖ", "3 — АЙ САҚШЫСЫ"},
        ["BACK"] = new[] {"НАЗАД", "АРТҚА"},
        ["Music"] = new[] {"Музыка", "Музыка"},
        ["Effects"] = new[] {"Звуки", "Дыбыстар"},
        ["Volume settings are saved automatically"] = new[] {"Громкость сохраняется автоматически", "Дыбыс деңгейі автоматты сақталады"},
        ["MENU"] = new[] {"МЕНЮ", "МӘЗІР"},
        ["Back to level select..."] = new[] {"Возвращаемся к выбору уровня…", "Деңгей таңдау мәзіріне оралу…"},
        ["YOU WIN!"] = new[] {"ТЫ ПОБЕДИЛ!", "СЕН ЖЕҢДІҢ!"},
        ["RESTART"] = new[] {"ЗАНОВО", "ҚАЙТА БАСТАУ"},
        ["RESUME"] = new[] {"ПРОДОЛЖИТЬ", "ЖАЛҒАСТЫРУ"},
        ["PAUSED"] = new[] {"ПАУЗА", "ҮЗІЛІС"},
        ["LEVELS"] = new[] {"УРОВНИ", "ДЕҢГЕЙЛЕР"},
        ["TRY AGAIN"] = new[] {"ПОПРОБУЙ ЕЩЁ", "ҚАЙТА БАЙҚАП КӨР"},
        ["MOON WARDEN"] = new[] {"ЛУННЫЙ СТРАЖ", "АЙ САҚШЫСЫ"},
        ["Coins"] = new[] {"Монеты", "Тиындар"},
        ["Lives"] = new[] {"Жизни", "Өмірлер"},
        ["HP"] = new[] {"Здоровье", "Денсаулық"},
        ["JUMP"] = new[] {"ПРЫЖОК", "СЕКІРУ"},
        ["FIRE"] = new[] {"ОГОНЬ", "АТУ"},
        ["FX ON"] = new[] {"ЭФФ. ВКЛ", "ӘСЕР ҚОСУЛЫ"},
        ["FX OFF"] = new[] {"ЭФФ. ВЫКЛ", "ӘСЕР ӨШІРУЛІ"},
        ["POOL ON"] = new[] {"ПУЛ ВКЛ.", "ПУЛ ҚОСУЛЫ"},
        ["POOL OFF"] = new[] {"ПУЛ ВЫКЛ.", "ПУЛ ӨШІРУЛІ"},
        ["Patrolling"] = new[] {"Патрулирует", "Күзетіп жүр"},
        ["Chasing"] = new[] {"Преследует", "Қуып келеді"},
        ["Preparing attack"] = new[] {"Готовит удар", "Соққыға дайын"},
        ["Recovering"] = new[] {"Восстанавливается", "Күш жинап жатыр"},
        ["Waiting"] = new[] {"Ожидает", "Күтіп тұр"},
        ["Keeping distance"] = new[] {"Держит дистанцию", "Аралық сақтайды"},
        ["Aiming"] = new[] {"Целится", "Көздеп тұр"},
        ["Reloading"] = new[] {"Перезаряжается", "Қайта оқтауда"},
        ["Preparing dash"] = new[] {"Готовит рывок", "Екпін алуда"},
        ["Dashing"] = new[] {"Рывок", "Ұмтылды"},
        ["Stunned"] = new[] {"Оглушён", "Есеңгіреп қалды"},
        ["Contact damage"] = new[] {"Урон при касании", "Жанасу зақымдайды"},
        ["Shockwave incoming"] = new[] {"Готовит волну", "Толқын дайындауда"},
        ["Second phase"] = new[] {"Вторая фаза", "Екінші кезең"},
        ["Collect all coins to open the portal!"] = new[] {"Собери все монеты, чтобы открыть портал!", "Порталды ашу үшін барлық тиынды жина!"},
        ["+1 LIFE (TEST AD)"] = new[] {"+1 ЖИЗНЬ (РЕКЛАМА)", "+1 ӨМІР (ЖАРНАМА)"},
        ["Privacy policy"] = new[] {"Конфиденциальность", "Құпиялық саясаты"},
        ["Ad status"] = new[] {"Статус рекламы", "Жарнама күйі"},
        ["RESET PROGRESS"] = new[] {"СБРОСИТЬ ПРОГРЕСС", "ІЛГЕРІЛЕУДІ ӨШІРУ"},
        ["RESET ALL PROGRESS?"] = new[] {"СБРОСИТЬ ВЕСЬ ПРОГРЕСС?", "БАРЛЫҚ ІЛГЕРІЛЕУДІ ӨШІРУ КЕРЕК ПЕ?"},
        ["CONFIRM"] = new[] {"ПОДТВЕРДИТЬ", "РАСТАУ"},
        ["CANCEL"] = new[] {"ОТМЕНА", "БАС ТАРТУ"}
    };

    public static string Get(string key)
    {
        int index = SaveSystem.LanguageIndex;
#if UNITY_EDITOR
        index = previewLanguage ?? index;
#endif
        return index is 1 or 2 && Strings.TryGetValue(key, out var translation) ? translation[index - 1] : key;
    }

#if UNITY_EDITOR
    static int? previewLanguage;

    public static void Preview(int? index)
    {
        previewLanguage = index;
        Changed?.Invoke();
    }
#endif

    public static void Apply(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var text in root.GetComponentsInChildren<Text>(true))
                if (text.GetComponent<ReleaseLocalizedLabel>() == null) Bind(text, text.text);
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text is TextMeshProUGUI && text.GetComponent<ReleaseLocalizedLabel>() == null)
                    Bind(text, text.text);
            }
        }
    }

    public static void Bind(Text text, string key)
    {
        if (!text.TryGetComponent<ReleaseLocalizedLabel>(out var label))
            label = text.gameObject.AddComponent<ReleaseLocalizedLabel>();
        font ??= Resources.Load<Font>("ReleaseSans");
        if (font != null) text.font = font;
        label.Set(text, key);
    }

    public static void Bind(TMP_Text text, string key)
    {
        if (!text.TryGetComponent<ReleaseLocalizedLabel>(out var label))
            label = text.gameObject.AddComponent<ReleaseLocalizedLabel>();
        font ??= Resources.Load<Font>("ReleaseSans");
        if (tmpFont == null && font != null)
        {
            tmpFont = TMP_FontAsset.CreateFontAsset(font);
            tmpFont.TryAddCharacters("ӘәҒғҚқҢңӨөҰұҮүҺһІі");
        }
        if (tmpFont != null) text.font = tmpFont;
        label.Set(text, key);
    }

    public static void Select(int index)
    {
        SaveSystem.SetLanguageIndex(index);
        Changed?.Invoke();
        UIManager.Instance?.RefreshHUD();
    }
}
