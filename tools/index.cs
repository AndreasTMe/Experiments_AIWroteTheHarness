// Indexes the Claude Code transcripts of experiment #1: one row per file, with dates and counts.
//
// Usage, from the repo root:
//   dotnet run tools/index.cs -- --out results/<date>-transcripts [--ids <file>] [--source <directory>]
//
// The ids file defaults to scratch/session-ids.csv, and the source to #1's folder under ~/.claude/projects.
//
// The transcripts are read in place and never written to. No text, ids, paths or times from them are written or
// printed: files go by the labels in the ids file (label,session,file), which git ignores, and timestamps are cut to
// UTC dates.
//
// What is counted, per file:
//   user_turns       messages I sent: user records whose origin is human, plus the ones sent while the agent was
//                    working, which are stored as queued_command attachments instead. Tool results, summaries written
//                    when the context was compacted, and notifications are user records too, and aren't counted.
//   assistant_turns  distinct message ids. One message is stored as several records, one per content block. Messages
//                    the client made up itself (model "<synthetic>") aren't counted.
//   tool_calls       distinct tool_use ids.
//   files_edited     distinct paths given to Edit, Write and NotebookEdit, in any folder. Files changed by shell
//                    commands aren't seen.
//
// Forked sessions repeat records from the session they came from, with the same ids. The rows count each file as it is,
// so they can't be added up; the totals in summary.json count every id once.

#:property PublishAot=false

using System.Globalization;
using System.Text.Json;

const string SyntheticModel = "<synthetic>";

string[] editTools = ["Edit", "Write", "NotebookEdit"];

string? outDirectory    = null;
var     idsPath         = Path.Combine("scratch", "session-ids.csv");
var     sourceDirectory = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
    ".claude",
    "projects",
    "D--Projects-Experiments-01-retries-all-the-way-down");

for (var i = 0; i < args.Length; i++)
{
    string Next() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"{args[i]} needs a value");

    switch (args[i])
    {
        case "--out":
            outDirectory = Next();
            break;
        case "--ids":
            idsPath = Next();
            break;
        case "--source":
            sourceDirectory = Next();
            break;
        default:
            throw new ArgumentException($"Unknown argument: {args[i]}");
    }
}

if (outDirectory is null)
{
    Console.Error.WriteLine("Usage: dotnet run tools/index.cs -- --out results/<date>-transcripts");
    return 1;
}

var files = File.ReadLines(idsPath)
    .Skip(1)
    .Where(static l => l.Length > 0)
    .Select(static l => l.Split(','))
    .Select(static c => (Label: c[0], File: c[2]))
    .OrderBy(static f => f.Label, StringComparer.Ordinal)
    .ToList();

// A transcript without a label would otherwise be left out of the index without a word.
var labelled   = files.Select(static f => f.File).ToHashSet(StringComparer.OrdinalIgnoreCase);
var unlabelled = Directory.EnumerateFiles(sourceDirectory, "*.jsonl", SearchOption.AllDirectories)
    .Count(f => !labelled.Contains(Path.GetRelativePath(sourceDirectory, f).Replace('\\', '/')));
if (unlabelled > 0)
{
    Console.Error.WriteLine($"{unlabelled} transcript files have no label in {idsPath}.");
    return 1;
}

var indexes = files.Select(f => ReadTranscript(f.Label, Path.Combine(sourceDirectory, f.File), editTools)).ToList();

Directory.CreateDirectory(outDirectory);

string[] header =
[
    "session,first_on,last_on,user_turns,assistant_turns,tool_calls,files_edited,model,cli_version",
];
var rows = indexes.Select(static x => string.Join(
    ',',
    x.Label,
    x.FirstOn,
    x.LastOn,
    x.UserTurns.Count,
    x.AssistantTurns.Count,
    x.ToolCalls.Count,
    x.FilesEdited.Count,
    string.Join(';', x.Models),
    string.Join(';', x.Versions)));
File.WriteAllText(Path.Combine(outDirectory, "sessions.csv"), string.Join('\n', [.. header, .. rows]) + "\n");

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    NewLine       = "\n",
};

var summary = new
{
    files             = indexes.Count,
    sessions          = indexes.Count(static x => !x.IsSubagent),
    subagents         = indexes.Count(static x => x.IsSubagent),
    firstOn           = indexes.Min(static x => x.FirstOn),
    lastOn            = indexes.Max(static x => x.LastOn),
    totalsCountedOnce = new
    {
        userTurns      = CountOnce(static x => x.UserTurns),
        assistantTurns = CountOnce(static x => x.AssistantTurns),
        toolCalls      = CountOnce(static x => x.ToolCalls),
        filesEdited    = CountOnce(static x => x.FilesEdited),
    },
    repeatedAcrossFiles = new
    {
        userTurns      = CountRepeats(static x => x.UserTurns),
        assistantTurns = CountRepeats(static x => x.AssistantTurns),
        toolCalls      = CountRepeats(static x => x.ToolCalls),
    },
    userTurnsSentWhileWorking = indexes.SelectMany(static x => x.QueuedTurns).Distinct().Count(),
    models                    = indexes.SelectMany(static x => x.Models).Distinct().Order(StringComparer.Ordinal),
    cliVersions               = indexes.SelectMany(static x => x.Versions).Distinct().Order(StringComparer.Ordinal),
};
WriteJson("summary.json", summary);

var config = new
{
    ranOn   = IsoDate(TimeProvider.System.GetUtcNow()),
    tool    = "tools/index.cs",
    runtime = Environment.Version.ToString(),
    source  = "Claude Code transcripts of experiment #1, listed in docs/sources.md",
    files   = indexes.Select(static x => new { file = x.Label, bytes = x.Bytes, lines = x.Lines }),
};
WriteJson("config.json", config);

Console.WriteLine($"Wrote {indexes.Count} rows to {outDirectory}.");
return 0;

int CountOnce(Func<TranscriptIndex, HashSet<string>> select) => indexes.SelectMany(select).Distinct().Count();

int CountRepeats(Func<TranscriptIndex, HashSet<string>> select) =>
    indexes.Sum(x => select(x).Count) - CountOnce(select);

void WriteJson<T>(string name, T value) =>
    File.WriteAllText(Path.Combine(outDirectory, name), JsonSerializer.Serialize(value, jsonOptions) + "\n");

static string IsoDate(DateTimeOffset value) =>
    value.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

static TranscriptIndex ReadTranscript(string label, string path, string[] editTools)
{
    var index = new TranscriptIndex(label, new FileInfo(path).Length);

    // Shared for writing too, so that reading can't get in the way of a session that is still open.
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    using var reader = new StreamReader(stream);

    while (reader.ReadLine() is { } line)
    {
        if (line.Length == 0)
        {
            continue;
        }

        index.Lines++;
        using var document = JsonDocument.Parse(line);
        var       record   = document.RootElement;

        if (Text(record, "timestamp") is { } timestamp)
        {
            index.Saw(IsoDate(DateTimeOffset.Parse(timestamp, CultureInfo.InvariantCulture)));
        }

        if (Text(record, "version") is { } version)
        {
            index.Versions.Add(version);
        }

        switch (Text(record, "type"))
        {
            case "user" when IsHuman(record):
                index.UserTurns.Add(Required(record, "uuid"));
                break;
            case "attachment" when record.GetProperty("attachment") is var attachment
                                   && Text(attachment, "type") == "queued_command"
                                   && IsHuman(attachment):
                index.UserTurns.Add(Required(record, "uuid"));
                index.QueuedTurns.Add(Required(record, "uuid"));
                break;
            case "assistant":
                ReadAssistant(index, record.GetProperty("message"), editTools);
                break;
        }
    }

    return index;
}

static void ReadAssistant(TranscriptIndex index, JsonElement message, string[] editTools)
{
    var model = Required(message, "model");
    if (model == SyntheticModel)
    {
        return;
    }

    index.Models.Add(model);
    index.AssistantTurns.Add(Required(message, "id"));

    foreach (var block in message.GetProperty("content").EnumerateArray())
    {
        if (Text(block, "type") != "tool_use")
        {
            continue;
        }

        index.ToolCalls.Add(Required(block, "id"));
        if (editTools.Contains(Required(block, "name")))
        {
            var input = block.GetProperty("input");
            var path  = Text(input, "file_path") ?? Required(input, "notebook_path");
            index.FilesEdited.Add(path.Replace('/', '\\').ToUpperInvariant());
        }
    }
}

static bool IsHuman(JsonElement element) =>
    element.TryGetProperty("origin", out var origin)
    && origin.ValueKind == JsonValueKind.Object
    && Text(origin, "kind") == "human";

static string? Text(JsonElement element, string name) =>
    element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

// The message names the missing property only, so that a failure can't print transcript text.
static string Required(JsonElement element, string name) =>
    Text(element, name) ?? throw new InvalidDataException($"A record has no '{name}'.");

/// <summary>
/// What one transcript file holds. The sets keep ids and paths in memory, to count each once; only their sizes are
/// written out.
/// </summary>
internal sealed class TranscriptIndex
{
    public string            Label          { get; }
    public long              Bytes          { get; }
    public int               Lines          { get; set; }
    public string?           FirstOn        { get; private set; }
    public string?           LastOn         { get; private set; }
    public HashSet<string>   UserTurns      { get; } = [];
    public HashSet<string>   QueuedTurns    { get; } = [];
    public HashSet<string>   AssistantTurns { get; } = [];
    public HashSet<string>   ToolCalls      { get; } = [];
    public HashSet<string>   FilesEdited    { get; } = [];
    public SortedSet<string> Models         { get; } = [with(StringComparer.Ordinal)];
    public SortedSet<string> Versions       { get; } = [with(StringComparer.Ordinal)];

    public bool IsSubagent => Label.Contains("-A", StringComparison.Ordinal);

    public TranscriptIndex(string label, long bytes)
    {
        Label = label;
        Bytes = bytes;
    }

    /// <summary>
    /// Widens the date range to include <paramref name="date"/>. ISO dates sort as text.
    /// </summary>
    public void Saw(string date)
    {
        if (FirstOn is null || string.CompareOrdinal(date, FirstOn) < 0)
        {
            FirstOn = date;
        }

        if (LastOn is null || string.CompareOrdinal(date, LastOn) > 0)
        {
            LastOn = date;
        }
    }
}
