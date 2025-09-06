using System.Collections.Generic;
using System.Text.Json;

public static class MaxIncreasingSubArray
{
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        //boş veya null liste kontrolü
        if (numbers == null || numbers.Count == 0) return "[]";

        //en iyi max toplam olan alt dizinin başlangıç indeksi ve uzunluğu
        int bestStart = 0, bestLen = 1;
        long bestSum = numbers[0]; // en iyi alt dizinin toplamı

        // şuanki alt dizinin başlangıç indeksi ve toplamı
        int curStart = 0;
        long curSum = numbers[0];

        // diziyi baştan sona tarayarak artan alt dizileri bul
        for (int i = 1; i < numbers.Count; i++)
        {
            //eğer şuanki eleman bir öncekinden büyükse,artan sıra devam ediyor
            if (numbers[i] > numbers[i - 1])
            {
                curSum += numbers[i]; // şuanki toplamı güncelle
            }
            else
            {
                //artan sıra kesildiğinde,şuanki alt diziyi değerlendiriyoruz
                int curLen = i - curStart;

                //eğer şuanki toplam daha büyükse veya eşitse ama uzunluk daha büyükse
                if (curSum > bestSum || (curSum == bestSum && curLen > bestLen))
                {
                    bestSum = curSum;
                    bestStart = curStart;
                    bestLen = curLen;
                }

                //yeni alt dizi başlatırız
                curStart = i;
                curSum = numbers[i];
            }
        }
        //son alt diziyi de kontrol ediyoruz 
        int lastLen = numbers.Count - curStart;
        if (curSum > bestSum || (curSum == bestSum && lastLen > bestLen))
        {
            bestSum = curSum;
            bestStart = curStart;
            bestLen = lastLen;
        }

        //en iyi alt diziyi çıkar ve JSON formatında döndür
        var result = numbers.GetRange(bestStart, bestLen);
        return JsonSerializer.Serialize(result);
    }
}