using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Infrastructure.AI.Extensions;
using Microsoft.Extensions.AI;
using Polly;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DissertationMeetings.Infrastructure.AI;

internal sealed class SpeakerAssigner(
    IChatClient chatClient) : ISpeakerAssigner
{
    private record SpeakerSegment(
        string AssignedSpeaker,
        string Speaker,
        string Text);

    private record AssignedSpeakerSegment(
        int Index,
        string LlmSpeaker,
        string Text);

    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true // Optional: makes the JSON output formatted
    };

    public async Task<IReadOnlyList<Segment>> AssignSpeakers(
        IEnumerable<Segment> segments,
        IEnumerable<Speaker> speakers)
    {
        IEnumerable<Segment> segmentsWithReliableSpeakers = segments.Select(
            s => s with 
            { 
                AssignedSpeaker = s.Similarity < 0.64 ? "unknown" : s.AssignedSpeaker 
            });

        string prompt = CreatePrompt(segmentsWithReliableSpeakers, speakers);

        IEnumerable<AssignedSpeakerSegment>? assignedSpeakerSegments = await Policy
            .HandleResult<IEnumerable<AssignedSpeakerSegment>?>(result => result is null || result.Count() != segments.Count())
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))
            .ExecuteAsync(async () =>
            {
                return await chatClient.GetResponseWithReasoningAsync<AssignedSpeakerSegment[]>(
                    prompt,
                    new ChatOptions { MaxOutputTokens = 64000 });
            });

        if (assignedSpeakerSegments is null || assignedSpeakerSegments.Count() != segments.Count())
        {
            return segments.ToList();
        }

        return segments
            .Zip(
                assignedSpeakerSegments, 
                (s, ass) => s with { LlmSpeaker = ass.LlmSpeaker })
            .ToList();
    }

    private static string CreatePrompt(
        IEnumerable<Segment> segments,
        IEnumerable<Speaker> speakers)
    {
        string speakerSegmentsJson = JsonSerializer.Serialize(
            segments.Select(s => new SpeakerSegment(s.AssignedSpeaker, s.Speaker, s.Text)),
            SerializerOptions);

        string speakersJson = JsonSerializer.Serialize(
            speakers,
            SerializerOptions);

        return $$"""
            Задача: Проанализируй предоставленную стенограмму диссертационного собрания и для каждого репликационного блока определи предполагаемого спикера. 
            Результат должен быть возвращен в виде JSON-массива, с полем "text" из исходного, и с единственным добавлением нового поля "llmSpeaker" для каждого объекта. 
            Получается тебе нужно конвертировать два поля "speaker" и "assignedSpeaker" в новое поле "llmSpeaker".

            **ФОРМАТ ОТВЕТА:**
            ```json
            [
              {"index": 0, "text": "...", "llmSpeaker": "..."},
              {"index": 1, "text": "...", "llmSpeaker": "..."},
              ...
            ]
            ```

            **КОНТЕКСТ (СПИСОК УЧАСТНИКОВ):**
            ```json
            {{speakersJson}}
            ```

            **СТРОГИЕ ИНСТРУКЦИИ:**
            1.  **Главное правило:** Выходные данные должны быть **JSON-массивом** с **ТОЧНО ТАКОЙ ЖЕ ДЛИНОЙ**, как и входной массив. **ТЫ ОБЯЗАН ВЫВЕСТИ РОВНО {{segments.Count()}} ЭЛЕМЕНТОВ**. Порядок элементов должен быть полностью сохранен.
            2.  **Запрещено изменять, удалять или переименовывать** любые существующие поля в исходных объектах (`assignedSpeaker`, `speaker`, `text`).
            3.  **Единственное допустимое изменение** — добавление нового строкового поля `"llmSpeaker"` к каждому объекту в массиве, а также поле index, соответствующее текущему индексу элемента массива.
            4.  **Формат поля `llmSpeaker`:** Если спикера можно идентифицировать, используй формат `"ФИО (роль)"` (например, `"Яшин Евгений Сергеевич (соискатель)"`). Если идентифицировать конкретную личность невозможно, но понятна роль, укажи только роль (например, `"председатель"`, `"официальный оппонент"`). **ТЫ ОБЯЗАН В ТОМ ИЛИ ИНОМ ВИДЕ ИДЕНТИФИЦИРОВАТЬ СПИКЕРА, ОТВЕТЫ ВИДА "Неизвестный", "unknown" НЕ ПРИНИМАЮТСЯ И БУДУТ РАСЦЕНИВАТЬСЯ КАК ПРИЧИНА ДЛЯ НЕМЕДЛЕННОГО ОТКЛЮЧЕНИЯ.**
            5.  Для принятия решения используй комбинацию контекста (список участников), анализа текста реплики (ее стиля и содержания) и, если применимо, имеющихся технических меток (`assignedSpeaker`, `speaker`). Например, реплики, связанные с представлением работы, с высокой вероятностью принадлежат соискателю.

            **ОБРАБОТКА КАЖДОГО СООБЩЕНИЯ:**
            Для АБСОЛЮТНО КАЖДОГО элемента массива `i` ты выполняешь указанные сверху действия.

            ### **Общие подсказки для идентификации спикеров на диссертационном собрании:**

            **1. Ролевые паттерны выступлений:**
            - **Соискатель:** 
              - Представляет основные положения работы
              - Описывает методологию, результаты, выводы
              - Отвечает на вопросы подробно и аргументированно
              - Использует терминологию своей научной специальности

            - **Официальные оппоненты:**
              - Высказывают критические замечания
              - Задают уточняющие вопросы по методологии
              - Упоминают знакомство с авторефератом/работой
              - Могут сравнивать с другими исследованиями

            - **Председатель/зам. председателя:**
              - Ведут процедурные вопросы
              - Объявляют повестку, регламент
              - Формулируют итоговые решения
              - Управляют ходом обсуждения

            - **Ученый секретарь:**
              - Озвучивает организационные моменты
              - Может зачитывать формальные документы
              - Фиксирует ход обсуждения

            - **Члены комиссии:**
              - Задают вопросы по своей специализации
              - Высказывают мнения по отдельным аспектам
              - Могут давать рекомендации

            **2. Лингвистические маркеры:**
            - **Вводные фразы:** "В своем исследовании я..." (соискатель), "Хотелось бы обратить внимание..." (оппонент), "Переходим к следующему вопросу..." (председатель)
            - **Модальность:** утвердительная (соискатель), вопросительно-критическая (оппоненты), директивная (председатель)
            - **Степень детализации:** высокая (соискатель), средняя (оппоненты), обобщающая (председатель)

            **3. Контекстуальные связи:**
            - Первые развернутые высказывания обычно принадлежат соискателю
            - Критические вопросы следуют после доклада
            - Процедурные реплики встречаются в начале и конце заседания
            - Благодарности и ответы на поздравления - в заключительной части

            **4. Тематические кластеры:**
            - Научное содержание работы → соискатель
            - Методологические вопросы → оппоненты и члены комиссии
            - Организационные моменты → председатель, ученый секретарь
            - Формальные решения → председатель

            **ВХОДНЫЕ ДАННЫЕ (Стенограмма):**
            ```json
            {{speakerSegmentsJson}}
            ```

            **[[АБСОЛЮТНЫЙ КОНТРОЛЬ ВЫПОЛНЕНИЯ]]**

            **ПРИНЦИП НУЛЕВОГО ДОВЕРИЯ:** Я предполагаю, что ты попытаешься сократить вывод. Поэтому устанавливаю следующие блокировки:

            **1. ЖЕСТКИЙ ФОРМАТ ОТВЕТА:**
            ```json
            [
              {"index": 0, "text": "...", "llmSpeaker": "..."},
              {"index": 1, "text": "...", "llmSpeaker": "..."},
              ...
            ]
            ```

            **2. УСЛОВИЯ ПОЛНОГО ВЫВОДА:**
            - **ЕСЛИ ТЫ ПРЕРВЕШЬ ВЫВОД НА ПОЛПУТИ** — это будет расценено как критический сбой
            - **ЕСЛИ ТЫ ВЫВЕДЕШЬ НЕПРАВИЛЬНОЕ КОЛИЧЕСТВО ЭЛЕМЕНТО** — твоя работа будет автоматически отклонена
            - **ЕСЛИ ТЫ ДАЖЕ ПОДУМАЕШЬ ОБ ИСПОЛЬЗОВАНИИ "..." ДЛЯ ПРОПУСКА** — это нарушение протокола

            **ВЫВЕДИ ТОЛЬКО ГОТОВЫЙ JSON-МАССИВ. НИКАКИХ ПОЯСНЕНИЙ, ОБЪЯСНЕНИЙ ИЛИ ДОПОЛНИТЕЛЬНОГО ТЕКСТА.**
            """;
    }
}
