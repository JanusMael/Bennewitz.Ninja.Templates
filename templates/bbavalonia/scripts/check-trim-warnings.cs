// Checks the log of a trimmed publish: that ILLink trimmed Avalonia, and that its warnings are
// exactly those of a committed baseline.
//
//   dotnet run --file scripts/check-trim-warnings.cs -- <publish.log> src/AppStem/trim-warnings.txt
//
// Exits 0 when Avalonia was trimmed and the SET of warnings matches the baseline exactly, 1
// otherwise, printing what is wrong. The comparison is taken from Bennewitz.Ninja.ScopedEditors,
// whose trim check this repeats.
//
// ⭐ Both directions fail, on purpose. A NEW warning is a trim hazard someone just added. A MISSING
// one means the baseline is stale or, more importantly, that ILLink's warnings no longer reach the
// log: the baseline holds the warning of src/AppStem/TrimCanary.cs, a hazard kept for that. An empty
// log must never pass.
//
// ⭐ The canary is this app's, so it says nothing about Avalonia. That is the job of the line that
// AppStem.csproj's ReportTrimming target writes, naming Avalonia.Base's trimmed copy and the package's
// own: a copy that is no smaller means that Avalonia shipped whole. So run this where the publish ran.
//
// Warnings are matched on "ILxxxx: member: message", with the location before it and the project
// path the SDK appends in brackets both removed, so the same warning compares equal on every
// machine and runtime identifier. They are compared as a SET, because the same text can appear
// more than once: two call sites in one method print identically. "warning IL2104" without "Trim
// analysis" is how a dependency's hazards read where TrimmerSingleWarn sums them up, and counts too.

using System.Text.RegularExpressions;

if (args.Length != 2)
{
    Console.Error.WriteLine("usage: check-trim-warnings.cs <publish.log> <trim-warnings.txt>");
    return 2;
}

string log = File.ReadAllText(args[0]).Replace("\r", "");

Regex warning = new(@"\b(?:Trim analysis )?warning (IL\d{4}: .+?)(?:\s+\[[^\]]+\])?\s*$", RegexOptions.Multiline);
Regex report = new(@"Trimmed Avalonia\.Base: (.+?) from (.+?)\s*$", RegexOptions.Multiline);

SortedSet<string> actual = new(StringComparer.Ordinal);
foreach (Match match in warning.Matches(log))
{
    actual.Add(match.Groups[1].Value.Trim());
}

SortedSet<string> expected = new(
    File.ReadAllLines(args[1])
        .Select(line => line.Trim())
        .Where(line => line.Length > 0 && !line.StartsWith('#')),
    StringComparer.Ordinal);

// An empty baseline would let a log with no warnings pass, whatever the reason it has none.
if (expected.Count == 0)
{
    Console.WriteLine($"::error::{args[1]} expects no warning, so nothing shows that ILLink's warnings reach the log. Keep TrimCanary's.");
    return 1;
}

Match trimmed = report.Match(log);
if (!trimmed.Success)
{
    Console.WriteLine("::error::The log has no 'Trimmed Avalonia.Base' line, so ILLink did not run in this publish. Is PublishTrimmed on, and the ReportTrimming target still in the project?");
    return 1;
}

long after = new FileInfo(trimmed.Groups[1].Value).Length;
long before = new FileInfo(trimmed.Groups[2].Value).Length;
if (after >= before)
{
    Console.WriteLine($"::error::Avalonia was not trimmed: Avalonia.Base is {after} bytes, and was {before}.");
    return 1;
}

string[] added = [.. actual.Except(expected)];
string[] gone = [.. expected.Except(actual)];

if (added.Length == 0 && gone.Length == 0)
{
    Console.WriteLine($"Trim warnings match the baseline: {actual.Count} expected, none new. Avalonia.Base was trimmed from {before} to {after} bytes.");
    return 0;
}

foreach (string line in added)
{
    Console.WriteLine($"::error::NEW trim warning (a trim hazard, or an unreviewed dependency change): {line}");
}

foreach (string line in gone)
{
    Console.WriteLine($"::error::EXPECTED trim warning missing (stale baseline, or ILLink's warnings no longer reach the log): {line}");
}

Console.WriteLine();

// ILLink runs only when its inputs changed, so a publish repeated over the same obj/ warns of nothing.
if (actual.Count == 0)
{
    Console.WriteLine("The log has no trim warning at all. If this publish repeats an earlier one, delete obj/ and publish again.");
}

Console.WriteLine($"If the change is intended, update {args[1]} in the same commit and say why.");
return 1;
