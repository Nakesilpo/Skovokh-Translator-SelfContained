using System.Collections.Generic;

namespace Skovokh_Translator.Self_Contained
{
    public static class Mappings
    {
        public static readonly Dictionary<string, string> LatinToSkovokhMappings = new()
        {
            { "o" , "o"    },
            { "h" , "hu"   },
            { "q" , "ku"   },
            { "C" , "gi"   },
            { "k" , "ke"   },
            { "K" , "ki"   },
            { "a" , "a"    },
            { "v" , "vih"  },
            { "l" , "lu"   },
            { "r" , "ru"   },
            { "g" , "g"    }, // a, e, i, o, and u.
            { "t" , "ta"   }, // Special rule || t if vowel is after
            { "d" , "di"   }, // Special rule || d if vowel is after
            { "p" , "po"   },
            { "T" , "te"   },
            { "c" , "si"   },
            { "x" , "ks"   },
            { "s" , "s"    },
            { "z" , "zet"  },
            { "Z" , "zuh"  },
            { "R" , "ro"   },
            { "S" , "shi"  },
            { "kH", "ka"   },
            { "KH", "khu"  },
            { "tH", "tu"   },
            { "TH", "kt"   },
            { "E" , "es"   },
            { "EE", "ee"   },
            { "y" , "ji"   },
            { "RH", "ko"   },
            { "EH", "ei"   }, // a, e, i, o, and u.
            { "rH", "re"   }, // Special rule || r if vowel is after
            { "u" , "uh"   },
            { "oe", "vhu"  },
            { "b" , "be"   },
            { "B" , "ba"   },
            { "bH", "bu"   },
            { "BH", "bo"   },
            { "L" , "la"   },
            { "zH", "zha"  },
            { "LH", "lo"   }, // a, e, i, o, and u.
            { "Le", "mu"   }, // Special rule || w if vowel is after
            { "va", "vha"  },
            { "ve", "ve"   }, // a, e, i, o, and u.
            { "V" , "wh"   }, // Special rule || w if vowel is after
            { "aH", "nu"   }, // a, e, i, o, and u.
            { "IH", "ih"   }, // Special rule || i if vowel is after
            { "uH", "ui"   },
            { " " , " "    },
            { "." , "."    },
            { "," , ","    },
            { "(" , " ("   },
            { ")" , ")"    },
            { "!" , "!"    },
            { "?" , "?"    },
            { "*" , "*"    },
            { ":" , ":"    },
            { "'" , "'"    },
            { "\"", "\""   },
        };

        public static readonly List<string> VowelRuleLetters = new()
        {
            "t", "d", "z", "rH", "u", "Le", "V", "aH", "IH"
        };

        public static readonly Dictionary<string, string> CutVowelRuleVersions = new()
        {
            { "t",  "t" },
            { "d",  "d" },
            { "z",  "z" },
            { "rH", "r" },
            { "Le", "m" },
            { "V",  "w" },
            { "aH", "n" },
            { "IH", "a" }
        };

        public static readonly List<string> VowelTriggers = new()
        {
            "o", "a", "EH", "u", "IH"
        };

        public static readonly Dictionary<string, string> LatinSkovokhImageKeys = new()
        {
            { "o" , "1"     },
            { "h" , "2"     },
            { "q" , "3"     },
            { "C" , "4"     },
            { "k" , "5"     },
            { "K" , "6"     },
            { "a" , "7"     },
            { "v" , "8"     },
            { "l" , "9"     },
            { "r" , "10"    },
            { "g" , "11"    },
            { "t" , "12"    },
            { "d" , "13"    },
            { "p" , "14"    },
            { "T" , "15"    },
            { "c" , "16"    },
            { "x" , "17"    },
            { "s" , "18"    },
            { "z" , "19"    },
            { "Z" , "20"    },
            { "R" , "21"    },
            { "S" , "22"    },
            { "kH", "23"    },
            { "KH", "24"    },
            { "tH", "25"    },
            { "TH", "26"    },
            { "E" , "27"    },
            { "EE", "28"    },
            { "y" , "29"    },
            { "RH", "30"    },
            { "EH", "31"    },
            { "rH", "32"    },
            { "u" , "33"    },
            { "oe", "34"    },
            { "b" , "35"    },
            { "B" , "36"    },
            { "bH", "37"    },
            { "BH", "38"    },
            { "L" , "39"    },
            { "zH", "40"    },
            { "LH", "41"    },
            { "Le", "42"    },
            { "va", "43"    },
            { "ve", "44"    },
            { "V" , "45"    },
            { "aH", "46"    },
            { "IH", "47"    },
            { "uH", "48"    },
            { " " , "space" },
            { "." , "49"    },
            { "," , "50"    },
            { "(" , "51"    },
            { ")" , "52"    },
            { "!" , "53"    },
            { "?" , "54"    },
            { "*" , "55"    },
            { ":" , "56"    },
            { "'" , "57"    },
            { "\"", "58"    },
        };
    }
}