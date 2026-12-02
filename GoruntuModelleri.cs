using System;
using System.Collections.Generic;
using Microsoft.ML.Data;

namespace ImageClassifier
{
    public class GoruntuGirdisi
    {
        public const int Genislik = 32;
        public const int Yukseklik = 32;
        public const int OzellikBoyutu = Genislik * Yukseklik;

        [VectorType(OzellikBoyutu)]
        public float[] Ozellikler { get; set; } = new float[OzellikBoyutu];

        public string Etiket { get; set; } = string.Empty;
    }

    public class HamTahmin
    {
        [ColumnName("PredictedLabel")]
        public string TahminEdilenEtiket { get; set; } = string.Empty;

        [ColumnName("Score")]
        public float[] Skorlar { get; set; } = Array.Empty<float>();
    }

    public class SinifSkoru
    {
        public string Etiket { get; set; } = string.Empty;
        public float Olasilik { get; set; }
    }

    public class TahminSonucu
    {
        public string TahminEdilenEtiket { get; set; } = string.Empty;
        public float GuvenSkoru { get; set; }
        public List<SinifSkoru> TumSkorlar { get; set; } = new List<SinifSkoru>();
    }
}
