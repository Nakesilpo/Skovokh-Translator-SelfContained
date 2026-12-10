using System.Text;

namespace Skovokh_Translator.Self_Contained
{
    public static class TranslationTools
    {
        public static string NonLettersOnly(string word)
        {
            StringBuilder result = new();
            foreach (var val in word)
                if (!char.IsLetter(val))
                    result.Append(val);
            return result.ToString();
        }

        public static string NonLetterSkovokhOnly(string word)
        {
            StringBuilder result = new();
            foreach (var val in word)
                if (IsNonLetterSkovokh(val))
                    result.Append(val);
            return result.ToString();
        }

        public static string LettersOnly(string word)
        {
            StringBuilder result = new();
            foreach (var val in word)
                if (char.IsLetter(val) && !IsNonLetterSkovokh(val))
                    result.Append(val);
            return result.ToString();
        }

        public static bool IsNonLetterSkovokh(char ch)
        {
            return ch == ' ' ||
                   ch == ',' ||
                   ch == '.' ||
                   ch == ':' ||
                   ch == ')' ||
                   ch == '(' ||
                   ch == '*' ||
                   ch == '\'' ||
                   ch == '"' ||
                   ch == '?' ||
                   ch == '!';
        }

        public static bool ImperfectLatinSkovokh(string str)
        {
            bool letter = false;
            bool none = false;
            foreach (var item in str)
            {
                if (!IsNonLetterSkovokh(item))
                    letter = true;
                if (IsNonLetterSkovokh(item))
                    none = true;
            }
            return none && letter;
        }

        public static void VowelRuleSolver(string[] lines, ref bool[] useCuts)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length == 1 && IsNonLetterSkovokh(lines[i][0]))
                    continue;

                if (Mappings.VowelRuleLetters.Contains(lines[i]))
                {
                    if (i + 1 <= lines.Length - 1 && Mappings.VowelTriggers.Contains(lines[i + 1]))
                        useCuts[i] = true;
                }
            }
        }

        public static string LatinSkovokhSlicer(string str)
        {
            var maps = Mappings.LatinToSkovokhMappings;
            StringBuilder final = new();
            string last = "";

            for (int i = 0; i < str.Length; i++)
            {
                var charc = str[i];

                if (IsNonLetterSkovokh(charc))
                {
                    final.Append(last).Append(charc).Append('_');
                    last = "";
                    continue;
                }

                last += charc;

                if (last.Length > 1)
                {
                    if (maps.ContainsKey(last))
                    {
                        final.Append(last).Append('_');
                        last = "";
                        continue;
                    }

                    string first = last[0].ToString();

                    if (maps.ContainsKey(first))
                    {
                        if (i < str.Length - 1)
                        {
                            if (!maps.ContainsKey(first + str[i + 1]))
                            {
                                final.Append(last[0]).Append('_');
                                last = last[1..];
                                continue;
                            }
                            else
                            {
                                final.Append(first + str[i + 1]).Append('_');
                                last = last[1..];
                            }
                        }
                        if (maps.ContainsKey(first) && (i >= str.Length - 1 || !maps.ContainsKey(first + str[i + 1])))
                        {
                            final.Append(last[0]).Append('_');
                            last = last[1..];
                            continue;
                        }
                        continue;
                    }

                    if (maps.ContainsKey(last[1].ToString()))
                    {
                        if (i < str.Length - 1 && maps.ContainsKey(last + str[i + 1]))
                        {
                            final.Append(last + str[i + 1]).Append('_');
                            last = "";
                            continue;
                        }

                        final.Append(last[1]).Append('_');
                        last = last[..1];
                        continue;
                    }
                }
            }

            if (last.Length != 0)
                final.Append(last).Append('_');

            return final.ToString();
        }
    }
}