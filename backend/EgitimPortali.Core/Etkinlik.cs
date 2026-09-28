using System;
using System.Collections.Generic;
using System.Text;

namespace EgitimPortali.Core;

public class Etkinlik
{
    // Id için özel bir kurala gerek yok, otomatik property kalabilir.
    public int Id { get; set; }

    // 1. Başlık Kuralı: Boş geçilemez
    private string _baslik;
    public string Baslik
    {
        get { return _baslik; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Hata: Etkinlik başlığı boş bırakılmamalıdır.");
            }
            _baslik = value;
        }
    }

    // 2. Tarih Kuralı: Geçmiş bir tarih girilemez
    private DateTime _tarih;
    public DateTime Tarih
    {
        get { return _tarih; }
        set
        {
            if (value < DateTime.UtcNow)
            {
                throw new ArgumentException("Hata: Etkinlik tarihi geçmiş bir zaman olmamalıdır.");
            }
            _tarih = value;
        }
    }

    // 3. Kontenjan Kuralı: 0 veya eksi olamaz
    private int _kontenjan;
    public int Kontenjan
    {
        get { return _kontenjan; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Hata: Kontenjan 0 veya daha küçük olmamalıdır.");
            }
            _kontenjan = value;
        }
    }
}