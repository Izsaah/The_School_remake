using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Thinh.Gameplay.Utils
{
    /// <summary>
    /// Tokenizes English speech transcripts on word boundaries and detects swear words
    /// without false positives on substrings (e.g. "classroom", "pass", "hello", "he'll").
    /// </summary>
    public static class SwearWordFilter
    {
        private static readonly Regex TagPattern = new Regex(@"\[[^\]]*\]|\([^)]*\)", RegexOptions.Compiled);
        private static readonly Regex TokenPattern = new Regex(@"[a-zA-Z0-9'*]+", RegexOptions.Compiled);

        private static readonly HashSet<string> SwearWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "fuck", "fucking", "fucked", "fucker", "fuckers", "fuckin", "motherfucker", "motherfuckers", "motherfucking",
            "shit", "shitting", "shitty", "shits", "bullshit",
            "bitch", "bitches", "bitching", "bitchy",
            "asshole", "assholes", "dumbass", "jackass", "smartass", "fatass",
            "bastard", "bastards",
            "cunt", "cunts",
            "dick", "dicks", "dickhead", "dickheads",
            "cock", "cocks", "cocksucker",
            "pussy", "pussies",
            "whore", "whores",
            "slut", "sluts",
            "wanker", "wankers",
            "twat", "twats",
            "bollocks",
            "damn", "dammit", "goddamn", "goddammit",
            "crap", "crappy",
            "hell",
            "f***", "f**k", "f*ck", "s***", "sh*t", "b****", "b*tch", "a**hole"
        };

        public static void RegisterWord(string word)
        {
            if (!string.IsNullOrWhiteSpace(word))
            {
                SwearWords.Add(word.Trim());
            }
        }

        public static void UnregisterWord(string word)
        {
            if (!string.IsNullOrWhiteSpace(word))
            {
                SwearWords.Remove(word.Trim());
            }
        }

        public static string SanitizeTranscript(string transcript)
        {
            if (string.IsNullOrWhiteSpace(transcript)) return string.Empty;
            return TagPattern.Replace(transcript, " ").Trim();
        }

        public static int CountMatches(string transcript, out string firstMatchedWord)
        {
            firstMatchedWord = string.Empty;
            string cleaned = SanitizeTranscript(transcript);
            if (string.IsNullOrEmpty(cleaned)) return 0;

            int count = 0;
            MatchCollection matches = TokenPattern.Matches(cleaned);
            for (int i = 0; i < matches.Count; i++)
            {
                string token = NormalizeToken(matches[i].Value);
                if (string.IsNullOrEmpty(token)) continue;

                if (SwearWords.Contains(token))
                {
                    if (count == 0) firstMatchedWord = token;
                    count++;
                }
            }

            return count;
        }

        public static bool ContainsSwearWord(string transcript, out string matchedWord)
        {
            return CountMatches(transcript, out matchedWord) > 0;
        }

        private static string NormalizeToken(string rawToken)
        {
            string token = rawToken.Trim('\'');
            if (token.EndsWith("'s", StringComparison.OrdinalIgnoreCase) && token.Length > 2)
            {
                token = token.Substring(0, token.Length - 2);
            }
            return token;
        }
    }
}
