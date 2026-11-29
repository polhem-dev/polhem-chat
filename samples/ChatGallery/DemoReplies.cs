namespace ChatGallery;

/// <summary>The texts <see cref="DemoChatClient"/> plays, in each <see cref="DemoLanguage"/>.</summary>
public sealed record DemoReplies(
    string City,
    string Reasoning,
    string ToolResult,
    string ToolError,
    string ConnectionLost,
    string Answer)
{
    public const string WeatherTool = "get_weather";

    private const string EnglishAnswer = """
        Here is the plan for **three days in Kyoto**, with the forecast the tool returned.

        ## Forecast

        | Day | Weather | High / low |
        |-----|---------|-----------|
        | Fri | Sunny | 18 / 9 °C |
        | Sat | Cloudy | 16 / 10 °C |
        | Sun | Light rain | 14 / 9 °C |

        ## Plan

        1. **Friday**: Fushimi Inari early, before the crowds, then Kiyomizu-dera.
        2. **Saturday**: Arashiyama bamboo grove and the river walk.
        3. **Sunday**: museums, since it rains. The *National Museum* is a good choice.

        > Bring a light umbrella for Sunday.

        Budget: $3 \times 12{,}000 = 36{,}000$ yen for the hotel, or per night
        $$\frac{36{,}000}{3} = 12{,}000$$

        ![Map of the three days](https://example.com/kyoto-map.png)

        The same plan as data, if you want to keep it:

        ```json
        { "city": "Kyoto", "days": ["Fushimi Inari", "Arashiyama", "Museums"] }
        ```

        Read more on [the city's site](https://kyoto.travel/en/).
        """;

    private const string TraditionalChineseAnswer = """
        這是**京都三日遊**的安排，天氣來自工具查到的預報。

        ## 天氣預報

        | 日期 | 天氣 | 高溫／低溫 |
        |------|------|-----------|
        | 週五 | 晴 | 18／9 °C |
        | 週六 | 多雲 | 16／10 °C |
        | 週日 | 小雨 | 14／9 °C |

        ## 行程

        1. **週五**：一早去伏見稻荷大社，避開人潮，再到清水寺。
        2. **週六**：嵐山竹林與河岸步道。
        3. **週日**：下雨，改逛博物館，*京都國立博物館*是不錯的選擇。

        > 週日記得帶把輕便的傘。

        **住宿預算**：$3 \times 12{,}000 = 36{,}000$ 日圓，每晚
        $$\frac{36{,}000}{3} = 12{,}000$$

        ![三日行程地圖](https://example.com/kyoto-map.png)

        同一份行程的資料格式，方便保存：

        ```json
        { "city": "京都", "days": ["伏見稻荷", "嵐山", "博物館"] }
        ```

        更多資訊見[京都觀光網站](https://kyoto.travel/tw/)。
        """;

    private const string SimplifiedChineseAnswer = """
        这是**京都三日游**的安排，天气来自工具查到的预报。

        ## 天气预报

        | 日期 | 天气 | 高温／低温 |
        |------|------|-----------|
        | 周五 | 晴 | 18／9 °C |
        | 周六 | 多云 | 16／10 °C |
        | 周日 | 小雨 | 14／9 °C |

        ## 行程

        1. **周五**：一早去伏见稻荷大社，避开人潮，再到清水寺。
        2. **周六**：岚山竹林与河岸步道。
        3. **周日**：下雨，改逛博物馆，*京都国立博物馆*是不错的选择。

        > 周日记得带把轻便的伞。

        **住宿预算**：$3 \times 12{,}000 = 36{,}000$ 日元，每晚
        $$\frac{36{,}000}{3} = 12{,}000$$

        ![三日行程地图](https://example.com/kyoto-map.png)

        同一份行程的数据格式，方便保存：

        ```json
        { "city": "京都", "days": ["伏见稻荷", "岚山", "博物馆"] }
        ```

        更多信息见[京都观光网站](https://kyoto.travel/cn/)。
        """;

    private const string JapaneseAnswer = """
        **京都の三日間**の旅程です。天気はツールで調べた予報によります。

        ## 天気予報

        | 日 | 天気 | 最高／最低 |
        |----|------|-----------|
        | 金 | 晴れ | 18／9 °C |
        | 土 | くもり | 16／10 °C |
        | 日 | 小雨 | 14／9 °C |

        ## 旅程

        1. **金曜日**：朝早く伏見稲荷大社へ行って混雑を避け、そのあと清水寺へ。
        2. **土曜日**：嵐山の竹林と川沿いの散歩道。
        3. **日曜日**：雨なので博物館へ。*京都国立博物館*がおすすめです。

        > 日曜日は軽い傘を持っていきましょう。

        **宿泊費**：$3 \times 12{,}000 = 36{,}000$ 円、一泊あたり
        $$\frac{36{,}000}{3} = 12{,}000$$

        ![三日間の旅程の地図](https://example.com/kyoto-map.png)

        同じ旅程をデータで残しておく場合はこちら：

        ```json
        { "city": "京都", "days": ["伏見稲荷", "嵐山", "博物館"] }
        ```

        詳しくは[京都観光Navi](https://ja.kyoto.travel/)をご覧ください。
        """;

    private static readonly DemoReplies s_english = new(
        City: "Kyoto",
        Reasoning: "The user wants a short trip plan. I should check the weather first, then put the outdoor sights on the "
            + "dry days and the museums on the rainy one.",
        ToolResult: "Fri: sunny, 18/9 °C. Sat: cloudy, 16/10 °C. Sun: light rain, 14/9 °C.",
        ToolError: "The weather service did not answer in time.",
        ConnectionLost: "The connection to the model was lost.",
        Answer: EnglishAnswer);

    private static readonly DemoReplies s_traditionalChinese = new(
        City: "京都",
        Reasoning: "使用者想要一份簡短的行程。先查天氣，再把戶外景點排在晴天，博物館排在下雨那天。",
        ToolResult: "週五：晴，18/9 °C。週六：多雲，16/10 °C。週日：小雨，14/9 °C。",
        ToolError: "天氣服務沒有及時回應。",
        ConnectionLost: "與模型的連線中斷了。",
        Answer: TraditionalChineseAnswer);

    private static readonly DemoReplies s_simplifiedChinese = new(
        City: "京都",
        Reasoning: "用户想要一份简短的行程。先查天气，再把户外景点排在晴天，博物馆排在下雨那天。",
        ToolResult: "周五：晴，18/9 °C。周六：多云，16/10 °C。周日：小雨，14/9 °C。",
        ToolError: "天气服务没有及时响应。",
        ConnectionLost: "与模型的连接中断了。",
        Answer: SimplifiedChineseAnswer);

    private static readonly DemoReplies s_japanese = new(
        City: "京都",
        Reasoning: "ユーザーは短い旅程を求めている。まず天気を調べ、晴れの日に屋外の名所、雨の日に博物館を入れる。",
        ToolResult: "金：晴れ、18/9 °C。土：くもり、16/10 °C。日：小雨、14/9 °C。",
        ToolError: "天気サービスが時間内に応答しませんでした。",
        ConnectionLost: "モデルとの接続が切れました。",
        Answer: JapaneseAnswer);

    // NOTE: Common characters that only Simplified Chinese writes this way. A prompt with any of them is taken as
    // Simplified Chinese, and any other Chinese prompt as Traditional. A scripted gallery needs no more than that.
    private const string SimplifiedOnly =
        "这们个来说时会为发东车门问题过还进对开关见长错误删规划游给写听让请谁读间应无与专业两从优传体儿军农决击则创别"
        + "办务动区华单卖号吗员团园图场块声处备复头学实导将层岁师带帮广张强归当录总战户报换据数机条极标树样档梦欢气汇"
        + "汉没温满点热爱现电画确离种称笔简红约级纪纸线练组细终经结绝统继续维编网联艺节药获虽装观视觉计认讨议记讲论设"
        + "访证评识词译试话该语课调谈谢负责货质购费资轮软轻较边达运远连选铁银钱闭闻队阳阴际陆难项顺须顾预领风飞饭验鱼"
        + "鸟龙岚";

    /// <summary>Returns the replies in the language of the prompt.</summary>
    public static DemoReplies For(string prompt)
    {
        var replies = LanguageOf(prompt) switch
        {
            DemoLanguage.TraditionalChinese => s_traditionalChinese,
            DemoLanguage.SimplifiedChinese => s_simplifiedChinese,
            DemoLanguage.Japanese => s_japanese,
            _ => s_english,
        };
        return AsksForLongReply(prompt)
            ? replies with { Answer = string.Join("\n\n---\n\n", Enumerable.Repeat(replies.Answer, 4)) }
            : replies;
    }

    /// <summary>Returns the question the host asks after a reply, in the language of the prompt.</summary>
    public static ChoiceEntry Choices(string prompt) => LanguageOf(prompt) switch
    {
        DemoLanguage.TraditionalChinese => new ChoiceEntry("接下來要做什麼？", ["給我長一點的回覆", "示範錯誤"]),
        DemoLanguage.SimplifiedChinese => new ChoiceEntry("接下来要做什么？", ["给我长一点的回复", "演示错误"]),
        DemoLanguage.Japanese => new ChoiceEntry("次はどうしますか？", ["長めの返信を見せて", "エラーを見せて"]),
        _ => new ChoiceEntry("What next?", ["Give me a long reply", "Show me an error"]),
    };

    public static bool AsksForError(string prompt) =>
        prompt.Contains("error", StringComparison.OrdinalIgnoreCase)
        || prompt.Contains("錯誤", StringComparison.Ordinal)
        || prompt.Contains("错误", StringComparison.Ordinal)
        || prompt.Contains("エラー", StringComparison.Ordinal);

    public static bool AsksForLongReply(string prompt) =>
        prompt.Contains("long", StringComparison.OrdinalIgnoreCase)
        || prompt.Contains('長', StringComparison.Ordinal)
        || prompt.Contains('长', StringComparison.Ordinal);

    /// <summary>
    /// Returns the language of a prompt: Japanese when it has any kana, Chinese in the script it uses when it has any other
    /// CJK character, and English otherwise.
    /// </summary>
    public static DemoLanguage LanguageOf(string prompt)
    {
        if (prompt.Any(IsKana))
        {
            return DemoLanguage.Japanese;
        }
        if (!prompt.Any(IsCjk))
        {
            return DemoLanguage.English;
        }
        return prompt.Any(character => SimplifiedOnly.Contains(character, StringComparison.Ordinal))
            ? DemoLanguage.SimplifiedChinese
            : DemoLanguage.TraditionalChinese;
    }

    private static bool IsCjk(char character) => character is >= '\u3400' and <= '\u9FFF';

    private static bool IsKana(char character) => character is >= '\u3041' and <= '\u30FF';
}
