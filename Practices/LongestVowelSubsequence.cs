using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Practices
{
    public static class LongestVowelSubsequence
    {
        private static readonly HashSet<char> Vowels = new("aeiouAEIOU");

        public static string LongestVowelSubsequenceAsJson(List<string> words)
        {
            // boş/null liste kontrolü → koruyucu koşul
            // (null referansa erişim hatasını ve gereksiz işlemeyi önler)
            if (words == null || words.Count == 0) return "[]";

            // sonuçları toplayacağımız liste
            // her eleman: new { word, sequence, length }
            var payload = new List<object>();

            // listedeki her kelime için çalış
            foreach (var w in words)
            {
                // kelime null/boş ise → en uzun sesli dizi yoktur
                if (string.IsNullOrEmpty(w))
                {
                    payload.Add(new { word = w, sequence = "", length = 0 });
                    continue;
                }

                // ilgili kelimede en uzun ardışık sesli dizi bilgisi
                // sequence: dizinin kendisi, length: dizinin uzunluğu
                var (seq, len) = FindLongestVowelSequence(w);

                // bu kelimeye ait sonucu payload'a ekle
                payload.Add(new { word = w, sequence = seq, length = len });
            }

            // tüm sonuçları JSON string olarak döndür
            return JsonSerializer.Serialize(payload);
        }

        // --------------------------------------------------------------
        // FindLongestVowelSequence
        // --------------------------------------------------------------
        // Girdi : Tek bir kelime (null/boş gelmez; üstte filtrelendi)
        // Çıktı : (sequence, length) → en uzun ardışık sesli dizi ve uzunluğu

        private static (string sequence, int length) FindLongestVowelSequence(string w)
        {
            // en iyi dizinin başlangıç indeksi ve uzunluğu
            int bestStart = 0;
            int bestLen = 0;

            // şu an devam eden dizinin başlangıç indeksi ve uzunluğu
            int curStart = 0;
            int curLen = 0;

            // kelimenin tüm karakterlerini sırayla gez
            for (int i = 0; i < w.Length; i++)
            {
                char ch = w[i];

                // sesli ise diziyi uzat
                if (Vowels.Contains(ch))
                {
                    // yeni bir dizi başlıyorsa başlangıcı işaretle
                    if (curLen == 0)
                    {
                        // dizi ilk defa başlıyorsa başlangıç indeksini kaydet
                        curStart = i;
                    }

                    // mevcut dizinin uzunluğunu arttır
                    curLen++;
                }
                // sesli değil ise dizi bitti, en iyisiyle kıyasla
                else
                {
                    // curLen > bestLen ise  yeni en iyi diziyi güncelle
                    if (curLen > bestLen)
                    {
                        bestLen = curLen;
                        bestStart = curStart;
                    }

                    // bir sonraki olası sesli dizi için sıfırla
                    curLen = 0;
                }
            }

            //döngü sonunda kelime sesli ile biterse yukarıdaki "else" bloğuna girmeden çıkılır.
            // bu yüzden finalde bir kez daha en iyi kıyas yapılır.
            if (curLen > bestLen)
            {
                bestLen = curLen;
                bestStart = curStart;
            }

            // en iyi koşuyu string olarak çıkar:
            // bestLen == 0 ise hiç sesli dizi yok demek  boş string döner
            string seq = (bestLen > 0) ? w.Substring(bestStart, bestLen) : "";

            // tuple (sequence, length) döndür
            return (seq, bestLen);
        }
    }
}
