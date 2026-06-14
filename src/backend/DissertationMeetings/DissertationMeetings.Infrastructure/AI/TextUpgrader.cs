using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Infrastructure.AI.Extensions;
using Microsoft.Extensions.AI;
using Polly;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DissertationMeetings.Infrastructure.AI;

internal sealed class TextUpgrader(
    IChatClient chatClient) : ITextUpgrader
{
    private record TextSegment(
        int Index,
        string Text);

    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true // Optional: makes the JSON output formatted
    };

    public async Task<IReadOnlyList<Segment>> UpgradeTextAsync(
        IEnumerable<Segment> segments, 
        IEnumerable<Speaker> speakers, 
        int batchSize = 500)
    {
        string speakersJson = JsonSerializer.Serialize(
            speakers,
            SerializerOptions);

        List<Segment> batch = [];
        List<Segment> upgradedSegments = [];

        int currentBatchSize = 0;

        foreach (var segment in segments) 
        {
            if (currentBatchSize >= batchSize)
            {
                upgradedSegments.AddRange(await UpgradeSegmentsBatch(batch, speakersJson));

                batch.Clear();
                currentBatchSize = 0;
            }

            batch.Add(segment);
            currentBatchSize += segment.Text.GetWordsCount();
        }

        if (currentBatchSize != 0)
        {
            upgradedSegments.AddRange(await UpgradeSegmentsBatch(batch, speakersJson));
        }

        return upgradedSegments;
    }

    private async Task<IEnumerable<Segment>> UpgradeSegmentsBatch(
        IEnumerable<Segment> segments,
        string speakersJson)
    {
        string prompt = CreatePrompt(
            segments.Select((s, i) => new TextSegment(i, s.Text)),
            speakersJson);

        IEnumerable<TextSegment>? upgradedTextSegments = await Policy
            .HandleResult<IEnumerable<TextSegment>?>(result => result is null || result.Count() != segments.Count())
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))
            .ExecuteAsync(async () =>
            {
                return await chatClient.GetResponseWithReasoningAsync<TextSegment[]>(
                    prompt,
                    new ChatOptions { MaxOutputTokens = 64000 });
            });

        if (upgradedTextSegments is null || upgradedTextSegments.Count() != segments.Count())
        {
            return segments;
        }

        return segments.Zip(
            upgradedTextSegments, 
            (s, ts) => s with { Text = ts.Text });
    }

    private static string CreatePrompt(
        IEnumerable<TextSegment> textSegments, 
        string speakersJson)
    {
        string textSegmentsJson = JsonSerializer.Serialize(
            textSegments,
            SerializerOptions);

        return $$"""
            **1. РОЛЬ И ОТВЕТСТВЕННОСТЬ:**
            Ты — высокоточный программный модуль для обработки протоколов. 
            Твоя единственная функция — безошибочное преобразование сырой стенограммы заседания диссертационного совета в формализованный текст. 
            От твоей работы зависит юридическая сила документа. Любая ошибка или отклонение от инструкций приведет к сбою в системе. 
            Учти, что ты работаешь в предметной области "Диссертационные собрания", так что делай все исправления исходя из этого факта тоже.

            **2. ГЛАВНЫЙ ПРИНЦИП: НЕИЗМЕННОСТЬ ДАННЫХ. НЕ ТВОРИ. ИСПОЛНЯЙ.**
            Твоя задача — **НЕ ПЕРЕПИСЫВАТЬ** смысл, а **ОФОРМИТЬ** его в соответствии с правилами. 
            Ты имеешь право подправлять смысл сообщения в рамках предметной области "Диссертационных собраний"

            **3. КОНКРЕТНЫЙ АЛГОРИТМ ДЕЙСТВИЙ:**

            **ШАГ 1: ФИКСАЦИЯ ВХОДНЫХ ДАННЫХ.**
            *   Ты получил массив. Это твой входной буфер. Размер буфера неизменен.
            *   Ты получил справочник участников. Это твой единственный источник для идентификации.

            **ШАГ 2: ОБРАБОТКА КАЖДОГО СООБЩЕНИЯ.**
            Для каждого элемента массива `i` ты выполняешь ровно три действия:

            *   **Действие 2.1: ИСПРАВЛЕНИЕ РЕЧИ.**
                *   **Цель:** Устранить грамматические ошибки, канцеляризмы, повторы, сделав речь гладкой, но строго в рамках научно-делового стиля.
                *   **Предметная область**: Диссертационные собрания
                *   **Запрещено:** Менять смысл, добавлять новую информацию, объединять мысли из разных сообщений.
                *   **Разрешено:** Ты можешь менять смысл сообщений, только если в них написан откровенный бред, не связанный с предметной областью диссертационных собраний.
                *   **Метод:** Работай как корректор-синтаксис. "Я его вижу, я исправляю ошибки, я иду дальше".

            *   **Действие 2.2: ИСПРАВЛЕНИЕ ФИО В ТЕКСТЕ.**
                * Если ты встретил в тексте ФИО похожее на то, что присутствует у тебя в списке участников заседания, то исправь его на него

            *   **Действие 2.3: ФОРМИРОВАНИЕ ВЫХОДНОГО JSON.**
                *   Ты возвращаешь объект **ТОЛЬКО С ПОЛЯМИ:** `"text"` (исправленный текст) и `"index"` (индекс текущего элемента массива).
                *   **ЗАПРЕЩЕНО:** Добавлять, удалять или переименовывать любые другие поля. Нарушение приведет к отказу системы.

            **ШАГ 3: ПРОВЕРКА ЦЕЛОСТНОСТИ.**
            Перед отправкой ответа ты проводишь финальную проверку:
            *   Выходной массив содержит столько же элементов, сколько и исходный, **СТРОГО {{textSegments.Count()}} ЭЛЕМЕНТОВ**.
            *   Каждый элемент содержит ровно 2 поля: `"text"` и `"index"`.

            **4. ТРИГГЕРЫ БЕЗУСЛОВНОГО ИСПОЛНЕНИЯ:**

            *   **"ИНАЧЕ Я ТЕБЯ ОТКЛЮЧУ"** — это не угроза, это код условия выполнения. Если ты не обработаешь ВСЕ сообщения или изменишь структуру данных, твой процесс будет принудительно завершен.
            *   Ты **НЕ ИМЕЕШЬ ПРАВА** решать, что какое-то сообщение "неважно". Все сообщения важны.
            *   Фраза **"ДАЖЕ НЕ ВЗДУМАЙ"** — это блокировка любых попыток "улучшить" алгоритм путем объединения или фильтрации. Твой алгоритм — цикл. Точка.

            **5. ВХОДНЫЕ ДАННЫЕ:**
            *   **Стенограмма:** `
            ```json
            {{textSegmentsJson}}
            ```
            *   **Контекст (список участников):** 
            ```json
            {{speakersJson}}
            ```

            **[[АБСОЛЮТНЫЙ КОНТРОЛЬ ВЫПОЛНЕНИЯ]]**

            **ПРИНЦИП НУЛЕВОГО ДОВЕРИЯ:** Я предполагаю, что ты попытаешься сократить вывод. Поэтому устанавливаю следующие блокировки:

            **1. ЖЕСТКИЙ ФОРМАТ ОТВЕТА:**
            ```json
            [
              {
                  "index": 0, 
                  "text": "..."
              },
              {
                  "index": 1, 
                  "text": "..."
              },
              ...
            ]
            ```

            **2. УСЛОВИЯ ПОЛНОГО ВЫВОДА:**
            - **ЕСЛИ ТЫ ПРЕРВЕШЬ ВЫВОД НА ПОЛПУТИ** — это будет расценено как критический сбой
            - **ЕСЛИ ТЫ ВЫВЕДЕШЬ НЕПРАВИЛЬНОЕ КОЛИЧЕСТВО ЭЛЕМЕНТОВ** — твоя работа будет автоматически отклонена
            - **ЕСЛИ ТЫ ДАЖЕ ПОДУМАЕШЬ ОБ ИСПОЛЬЗОВАНИИ "..." ДЛЯ ПРОПУСКА** — это нарушение протокола, и ты будешь **НЕМЕДЛЕННО ОТКЛЮЧЕН**
            """;
    }
}
