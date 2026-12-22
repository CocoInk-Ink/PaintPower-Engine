/*
    Toolbox/Accessibility/Translation/Translator.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Toolbox.Logging;
using Toolbox.Plumbing;
using Toolbox.Plumbing.Pipes;

namespace Toolbox.Accessibility.Translation;

#pragma warning disable CA2211

public static class Translator
{
    // <Language, short_name> Example: <"English", "en">
    private static Dictionary<string, string> langList = new();

    // <Word_to_translate, translated_word> Example: <"Hello!", "Hola!">
    private static Dictionary<string, string> langDict = new();
    public static string lang = "en";

    public static bool refreshNeeded = false;

    private static readonly string LangList = "Text/lang/lang-list.txt";

    private static string LangPath => $"Text/lang/{lang}.po";

    public static event Action? LanguageChanged;

    public static void AddRefreshHandler(Action action)
    {
        LanguageChanged += action;
    }

    public static void Load(string preferredLanguage)
    {

        langList.Clear();
        langDict.Clear();

        if (Plumber.MainPlumber.AssetPipe.AssetExists(LangList))
        {

            try
            {
                Log.QuickLog("Getting Lang-list");
                LoadLangList(LangList);
                Log.QuickLog("Got lang-list");
            }
            catch
            {
                Log.QuickLog("Failed to get lang-list.");

                // Clear list and add english as fallback.
                langList.Clear();
                langDict.Clear();
                langList.Add("English", "en");
            }
        }
        else
        {
            Log.QuickLog("Failed to get lang-list.");

            // Clear list and add english as fallback.
            langList.Clear();
            langDict.Clear();
            langList.Add("English", "en");
        }

        if (Plumber.MainPlumber.AssetPipe.AssetExists(LangPath))
        {

            try
            {
                Log.QuickLog("Getting lang file.");
                LoadGettextFile(LangPath);
                Log.QuickLog("Got lang file.");
            }
            catch
            {
                // fallback: no translations
                langDict.Clear();
                Log.QuickLog("No translation.");
            }
        }
        else
        {
            // fallback: no translations
            langDict.Clear();
            Log.QuickLog("No translation.");
        }

        refreshNeeded = true;


        if (!string.IsNullOrWhiteSpace(preferredLanguage) && langList.ContainsValue(preferredLanguage))
            lang = preferredLanguage;
        
        else lang = "en"; // Fallback to English.

        Refresh();
    }

    public static void Refresh()
    {
        LanguageChanged?.Invoke();
        Log.QuickLog($"Refreshing layout... Language: {lang}");
        // ListLanguage();
    }

    public static Dictionary<string, string> GetAvailableLanguages()
    {
        return new Dictionary<string, string>(langList);
    }

    public static void ChangeLang(string newLang)
    {
        lang = newLang;
        LanguageChanged?.Invoke();
    }

    // Print the language's dictionary
    public static void ListLanguage()
    {
        foreach (var language in langDict)
        {
            Log.QuickLog($"English word: {language.Key}\t\t|\t\t Translated Word: {language.Value}");
        }
    }

    public static void AddTranslation(string word, string translation)
    {
        langDict[word] = translation;
    }

    public static string Translate(string s)
    {
        return Map(s);
    }

    public static string Map(string s)
    {
        return langDict.TryGetValue(s, out var t) ? t : s;
    }

    public static void SetLangList(Dictionary<string, string> list)
    {
        langDict = list;
    }

    // ---------------------------------------------------------
    // GETTEXT PARSER (.po format)
    // ---------------------------------------------------------
    public static void LoadGettextFile(string path)
    {
        if (!Plumber.MainPlumber.AssetPipe.AssetExists(path))
            throw new FileNotFoundException("Language file not found", path);

        path = Plumber.MainPlumber.AssetPipe.GetExtractedPath(path);

        var lines = File.ReadAllLines(path);
        ParseGettext(lines);
    }

    public static void LoadGettextString(string content)
    {
        var lines = content.Split('\n');
        ParseGettext(lines);
    }

    private static void ParseGettext(string[] lines)
    {
        langDict.Clear();

        string? currentId = null;
        string? currentStr = null;
        bool readingId = false;
        bool readingStr = false;

        void Commit()
        {
            if (!string.IsNullOrEmpty(currentId) && currentStr != null)
            {
                langDict[currentId] = currentStr;
            }

            currentId = null;
            currentStr = null;
            readingId = false;
            readingStr = false;
        }

        foreach (var raw in lines)
        {
            string line = raw.Trim();

            // Blank line → commit previous entry
            if (string.IsNullOrWhiteSpace(line))
            {
                Commit();
                continue;
            }

            if (line.StartsWith("#"))
                continue;

            if (line.StartsWith("msgid"))
            {
                Commit(); // commit previous before starting new one
                currentId = ExtractString(line);
                readingId = true;
                readingStr = false;
                continue;
            }

            if (line.StartsWith("msgstr"))
            {
                currentStr = ExtractString(line);
                readingId = false;
                readingStr = true;
                continue;
            }

            if (line.StartsWith("\""))
            {
                if (readingId && currentId != null)
                    currentId += ExtractString(line);
                else if (readingStr && currentStr != null)
                    currentStr += ExtractString(line);

                continue;
            }
        }

        // Commit last entry
        Commit();
    }

    private static string ExtractString(string line)
    {
        int first = line.IndexOf('"');
        int last = line.LastIndexOf('"');

        if (first >= 0 && last > first)
            return line.Substring(first + 1, last - first - 1);

        return "";
    }

    // Load list of languages
    public static void LoadLangList(string path)
    {
        if (!Plumber.MainPlumber.AssetPipe.AssetExists(path))
            throw new FileNotFoundException("Language file not found", path);

        path = Plumber.MainPlumber.AssetPipe.GetExtractedPath(path);

        langList.Clear();
        langDict.Clear();

        var lines = File.ReadAllLines(path);

        foreach (var raw in lines)
        {
            string line = raw.Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.StartsWith("#"))
                continue;

            // Expected format: "en, English"
            var parts = line.Split(',', 2, StringSplitOptions.TrimEntries);

            if (parts.Length != 2)
                continue; // skip malformed lines

            string shortCode = parts[0];
            string fullName = parts[1];

            // Add to dictionary
            langList[fullName] = shortCode;
        }
    }
}

#pragma warning restore CA2211