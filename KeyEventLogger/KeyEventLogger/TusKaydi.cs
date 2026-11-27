using System;

namespace KeyEventLogger
{
    // Basılan tek bir tuşun bilgisi
    public class TusKaydi
    {
        public DateTime Zaman { get; } = DateTime.Now;
        public string Tus { get; }

        public TusKaydi(string tus)
        {
            Tus = tus;
        }

        public override string ToString() => $"{Zaman:dd.MM.yyyy HH:mm:ss}  -  {Tus}";
    }
}