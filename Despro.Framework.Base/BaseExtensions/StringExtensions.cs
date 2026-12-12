namespace Despro.Framework.Base.BaseExtensions;

public static class StringExtensions
{
    extension(string persianDigit)
    {
        public string ConvertNumPersianToEnglish()
        {
            var result = "";

            foreach (var t in persianDigit)
                result += t switch
                {
                    '۰' => '0',
                    '۱' => '1',
                    '۲' => '2',
                    '۳' => '3',
                    '۴' => '4',
                    '۵' => '5',
                    '۶' => '6',
                    '۷' => '7',
                    '۸' => '8',
                    '۹' => '9',
                    _ => t
                };

            return result;
        }

        public string ConvertArabicCharsToPersianChars()
        {
            return persianDigit.Replace("ﮎ", "ک").Replace("ﮏ", "ک").Replace("ﮐ", "ک").Replace("ﮑ", "ک").Replace("ك", "ک")
                .Replace("ي", "ی");
        }
    }
}