namespace Trending_Repos;

public static class LanguageColors
{
    private static readonly Dictionary<string, string> Colors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["C#"] = "\u001b[38;5;59m",           // Purple
        ["TypeScript"] = "\u001b[38;5;74m",   // Blue
        ["JavaScript"] = "\u001b[38;5;220m",  // Yellow
        ["Python"] = "\u001b[38;5;76m",       // Green-Blue
        ["Go"] = "\u001b[38;5;51m",           // Cyan
        ["Rust"] = "\u001b[38;5;180m",        // Orange
        ["Java"] = "\u001b[38;5;208m",        // Orange
        ["Ruby"] = "\u001b[38;5;196m",        // Red
        ["HTML"] = "\u001b[38;5;202m",        // Orange-Red
        ["CSS"] = "\u001b[38;5;161m",         // Pink
        ["Shell"] = "\u001b[38;5;114m",       // Green
        ["Dart"] = "\u001b[38;5;51m",         // Bright Cyan
        ["Kotlin"] = "\u001b[38;5;141m",      // Purple
        ["Swift"] = "\u001b[38;5;208m",       // Orange
    };

    public static string GetColor(string? lang) =>
        lang is not null && Colors.TryGetValue(lang, out var color) ? color : "\u001b[38;5;245m";

    public static string Reset => "\u001b[0m";
    public static string Dot => "●";
}