using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using static Skovokh_Translator.Self_Contained.TranslationTools;

namespace Skovokh_Translator.Self_Contained
{
    public sealed class SkovokhTranslator
    {
        public Dictionary<string, string> EnglishToLatinSkov { get; }
        public Dictionary<string, string> LatinToSkovokh { get; }
        public List<(string, string)> EnglishToSkovokh { get; } = new();
        public List<(string, string)> LatinToEnglish { get; } = new();

        public string LangDirectory { get; }

        public SkovokhTranslator(string? langDirectory = null)
        {
            LangDirectory = langDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lang");

            EnglishToLatinSkov = GccConverter.Deserialize(Path.Combine(LangDirectory, "EngLatinSkovokh.gcc"));
            LatinToSkovokh = GccConverter.Deserialize(Path.Combine(LangDirectory, "LatinSkovokhToSkovokh.gcc"));

            RegenerateTupleLists();
        }

        public SkovokhTranslator(
            Dictionary<string, string> englishToLatinSkov,
            Dictionary<string, string> latinToSkovokh,
            string? langDirectory = null)
        {
            LangDirectory = langDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lang");
            EnglishToLatinSkov = englishToLatinSkov ?? new Dictionary<string, string>();
            LatinToSkovokh = latinToSkovokh ?? new Dictionary<string, string>();

            RegenerateTupleLists();
        }

        public void RegenerateTupleLists()
        {
            LatinToEnglish.Clear();
            EnglishToSkovokh.Clear();

            foreach (var pair in EnglishToLatinSkov)
                LatinToEnglish.Add((pair.Value, pair.Key));

            foreach (var englat in EnglishToLatinSkov)
            {
                if (LatinToSkovokh.TryGetValue(englat.Value, out var skov))
                    EnglishToSkovokh.Add((englat.Key, skov));
            }
        }

        public string Translate(string input, TranslationMode mode)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            StringBuilder result = new();

            switch (mode)
            {
                case TranslationMode.EnglishToLatin:
                    foreach (var word in input.Split(' '))
                    {
                        var onlyLetters = LettersOnly(word);
                        if (EnglishToLatinSkov.TryGetValue(onlyLetters, out var latin))
                            result.Append(latin).Append(NonLettersOnly(word)).Append(' ');
                    }
                    break;

                case TranslationMode.EnglishToSkovokh:
                    foreach (var word in input.Split(' '))
                    {
                        var onlyLetters = LettersOnly(word);
                        if (EnglishToLatinSkov.TryGetValue(onlyLetters, out var latin) &&
                            LatinToSkovokh.TryGetValue(latin, out var skov))
                        {
                            result.Append(skov).Append(NonLettersOnly(word)).Append(' ');
                        }
                    }
                    break;

                case TranslationMode.LatinToEnglish:
                    foreach (var word in input.Split(' '))
                    {
                        var onlyLetters = LettersOnly(word);
                        foreach (var key in LatinToEnglish)
                        {
                            if (string.Equals(key.Item1, onlyLetters, StringComparison.InvariantCulture))
                            {
                                result.Append(LettersOnly(key.Item2)).Append(NonLettersOnly(word)).Append(' ');
                                break;
                            }
                        }
                    }
                    break;

                case TranslationMode.LatinToSkovokh:
                    foreach (var word in input.Split(' '))
                    {
                        var onlyLetters = LettersOnly(word);
                        if (LatinToSkovokh.TryGetValue(onlyLetters, out var skov))
                            result.Append(skov).Append(NonLettersOnly(word)).Append(' ');
                    }
                    break;

                case TranslationMode.SkovokhToLatin:
                    foreach (var word in input.Split(' '))
                    {
                        var onlyLetters = LettersOnly(word);
                        foreach (var pair in LatinToSkovokh)
                        {
                            if (string.Equals(pair.Value, onlyLetters, StringComparison.InvariantCulture))
                            {
                                result.Append(pair.Key).Append(NonLettersOnly(word)).Append(' ');
                                break;
                            }
                        }
                    }
                    break;

                case TranslationMode.SkovokhToEnglish:
                    foreach (var word in input.Split(' '))
                    {
                        var onlyLetters = LettersOnly(word);
                        foreach (var pair in EnglishToSkovokh)
                        {
                            if (pair.Item2 == onlyLetters)
                            {
                                result.Append(pair.Item1).Append(' ');
                                break;
                            }
                        }
                    }
                    break;
            }

            return result.ToString();
        }

        public static string ConvertLatinToSkovokh(string latinText)
        {
            var letters = LatinSkovokhSlicer(latinText + " ").Split('_');
            bool[] useCutVowel = new bool[letters.Length];
            StringBuilder str = new();

            VowelRuleSolver(letters, ref useCutVowel);

            var maps = Mappings.LatinToSkovokhMappings;
            var cuts = Mappings.CutVowelRuleVersions;

            for (int i = 0; i < letters.Length; i++)
            {
                var item = letters[i];
                if (string.IsNullOrEmpty(item))
                    continue;

                if (useCutVowel[i])
                {
                    if (ImperfectLatinSkovokh(item))
                    {
                        string l = LettersOnly(item);
                        string nl = NonLetterSkovokhOnly(item);
                        str.Append(cuts.TryGetValue(l, out var cutL) ? cutL : maps[l]);
                        str.Append(cuts.TryGetValue(nl, out var cutNl) ? cutNl : maps[nl]);
                    }
                    else
                    {
                        str.Append(cuts.TryGetValue(item, out var cut) ? cut : maps[item]);
                    }
                }
                else
                {
                    if (ImperfectLatinSkovokh(item))
                    {
                        str.Append(maps[LettersOnly(item)]);
                        str.Append(maps[NonLetterSkovokhOnly(item)]);
                    }
                    else
                    {
                        str.Append(maps[item]);
                    }
                }
            }

            return str.ToString().Trim();
        }

        public void AddWord(string englishText, string latinText, bool saveToDisk = true)
        {
            string eng = englishText.Trim();
            string lat = latinText.Trim();
            string skov = ConvertLatinToSkovokh(lat);

            if (EnglishToLatinSkov.ContainsKey(eng))
                throw new InvalidOperationException("English To Latin Dictionary already contains this key.");

            if (LatinToSkovokh.ContainsKey(lat))
                throw new InvalidOperationException("Latin To Skovokh Dictionary already contains this key.");

            EnglishToLatinSkov.Add(eng, lat);
            LatinToSkovokh.Add(lat, skov);

            if (saveToDisk)
            {
                GccConverter.Serialize(Path.Combine(LangDirectory, "EngLatinSkovokh.gcc"), EnglishToLatinSkov);
                GccConverter.Serialize(Path.Combine(LangDirectory, "LatinSkovokhToSkovokh.gcc"), LatinToSkovokh);
            }

            RegenerateTupleLists();
        }

        public GeneratedImage? GenerateImageFromSkovokh(string skovokhText, LayerMode layerMode)
        {
            if (string.IsNullOrWhiteSpace(skovokhText))
                return null;

            StringBuilder result = new();
            foreach (var word in skovokhText.Split(' '))
            {
                var onlyLetters = LettersOnly(word);
                bool found = false;

                foreach (var pair in LatinToSkovokh)
                {
                    if (string.Equals(pair.Value, onlyLetters, StringComparison.InvariantCulture))
                    {
                        result.Append(pair.Key).Append(NonLetterSkovokhOnly(word)).Append(' ');
                        found = true;
                        break;
                    }
                }

                if (!found && word.Length == 1 && char.IsPunctuation(word[0]))
                    result.Append(word).Append(' ');
            }

            var letters = LatinSkovokhSlicer(result.ToString()).Split('_');
            if (letters.Length - 1 < 1)
                return null;

            List<string> imageKeys = new();
            foreach (var slice in letters)
            {
                if (ImperfectLatinSkovokh(slice))
                {
                    imageKeys.Add(Mappings.LatinSkovokhImageKeys[LettersOnly(slice)]);
                    imageKeys.Add(Mappings.LatinSkovokhImageKeys[NonLetterSkovokhOnly(slice)]);
                }
                else if (slice != "")
                {
                    imageKeys.Add(Mappings.LatinSkovokhImageKeys[slice]);
                }
            }

            return imageKeys.Count > 0 ? ImageGeneration.CombineImages(imageKeys.ToArray(), layerMode) : null;
        }
    }
}