using NUnit.Framework;
using UnityEngine;

namespace GRA.Tests
{
    public class RytmBieguTests
    {
        private const float Tolerancja = 0.0001f;

        [Test]
        public void Faza_ZostajeZnormalizowanaDoPrzedzialuJednoscowego()
        {
            Assert.AreEqual(0.25f, RytmBiegu.NormalizujFaze(1.25f), Tolerancja);
            Assert.AreEqual(0.75f, RytmBiegu.NormalizujFaze(-0.25f), Tolerancja);
            Assert.AreEqual(0f, RytmBiegu.NormalizujFaze(3f), Tolerancja);
        }

        [Test]
        public void Uda_PracujaWPrzeciwfazieMiedzyStronami()
        {
            foreach (float faza in new[] { 0f, 0.13f, 0.25f, 0.42f, 0.77f })
            {
                float prawa = RytmBiegu.KatUda(faza, 50f);
                float lewa = RytmBiegu.KatUda(faza + RytmBiegu.PrzesunieciePolCyklu, 50f);
                Assert.AreEqual(-prawa, lewa, Tolerancja);
            }
        }

        [Test]
        public void Ramiona_SaWPrzeciwfazieDoUdaTejSamejStrony()
        {
            foreach (float faza in new[] { 0f, 0.2f, 0.5f, 0.83f })
            {
                float katUda = RytmBiegu.KatUda(faza, 40f);
                float katRamienia = RytmBiegu.KatRamienia(faza, 40f);
                Assert.AreEqual(-katUda, katRamienia, Tolerancja);
            }
        }

        [Test]
        public void KatUda_AmplitudaZostajePrzycietaDoBezpiecznegoZakresu()
        {
            foreach (float faza in new[] { 0.1f, 0.25f, 0.6f })
            {
                float kat = RytmBiegu.KatUda(faza, 500f);
                float katGranica = RytmBiegu.KatUda(faza, 70f);
                float katZero = RytmBiegu.KatUda(faza, 0f);
                float katMinimalna = RytmBiegu.KatUda(faza, 5f);
                Assert.AreEqual(katGranica, kat, Tolerancja);
                Assert.AreEqual(katMinimalna, katZero, Tolerancja);
                Assert.LessOrEqual(Mathf.Abs(kat), 70f + Tolerancja);
            }
        }

        [Test]
        public void Kolano_ZginaSieTylkoWJednaStroneIWBezpiecznymZakresie()
        {
            for (int i = 0; i < 12; i++)
            {
                float faza = i / 12f;
                float kat = RytmBiegu.KatKolana(faza);
                Assert.GreaterOrEqual(kat, 0f);
                Assert.LessOrEqual(kat, 90f);
            }
        }

        [Test]
        public void Przedramie_ZawszePrzynajmniejLekkoZgiete()
        {
            for (int i = 0; i < 12; i++)
            {
                float faza = i / 12f;
                float kat = RytmBiegu.KatPrzedramienia(faza);
                Assert.GreaterOrEqual(kat, 30f);
                Assert.LessOrEqual(kat, 100f);
            }
        }

        [Test]
        public void PrzechylTuluvia_PozostajeSubtelny()
        {
            for (int i = 0; i < 12; i++)
            {
                float faza = i / 12f;
                Assert.LessOrEqual(Mathf.Abs(RytmBiegu.PrzechylTuluvia(faza)), 6f);
            }
        }

        [Test]
        public void WzniosMiednicy_JestMalyWzgedemWysokosciPostaci()
        {
            for (int i = 0; i < 12; i++)
            {
                float faza = i / 12f;
                Assert.LessOrEqual(Mathf.Abs(RytmBiegu.WzniosMiednicy(faza)), 0.06f);
            }
        }

        [Test]
        public void Rytm_JestOkresowyPelnyCykl()
        {
            foreach (float faza in new[] { 0.11f, 0.37f, 0.64f })
            {
                Assert.AreEqual(RytmBiegu.KatUda(faza, 50f), RytmBiegu.KatUda(faza + 1f, 50f), Tolerancja);
                Assert.AreEqual(RytmBiegu.KatKolana(faza), RytmBiegu.KatKolana(faza + 1f), Tolerancja);
                Assert.AreEqual(RytmBiegu.KatRamienia(faza, 40f), RytmBiegu.KatRamienia(faza + 1f, 40f), Tolerancja);
            }
        }
    }
}
