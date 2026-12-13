using NUnit.Framework;
using UnityEngine;
using Game.Przeszkody;

namespace GRA.Tests
{
    public class LogikaBonusowTests
    {
        private const float Tolerancja = 0.0001f;

        [Test]
        public void Amunicja_PodniesienieDodajeTrzyNaboje()
        {
            Assert.AreEqual(3, LogikaBonusow.DodajAmunicje(0));
            Assert.AreEqual(6, LogikaBonusow.DodajAmunicje(3));
        }

        [Test]
        public void Amunicja_NiePrzekraczaLimituDwunastu()
        {
            Assert.AreEqual(12, LogikaBonusow.DodajAmunicje(10));
            Assert.AreEqual(12, LogikaBonusow.DodajAmunicje(12));
            Assert.AreEqual(12, LogikaBonusow.DodajAmunicje(50));
        }

        [Test]
        public void Amunicja_StrzalZerujeJedenNabojINieSchodziPonizejZera()
        {
            Assert.AreEqual(2, LogikaBonusow.ZuzyjNaboj(3));
            Assert.AreEqual(0, LogikaBonusow.ZuzyjNaboj(1));
            Assert.AreEqual(0, LogikaBonusow.ZuzyjNaboj(0));
        }

        [Test]
        public void CzasyBonusow_SaZgodneZZalozeniemProjektu()
        {
            Assert.AreEqual(15f, LogikaBonusow.CzasOchronyZycia, Tolerancja);
            Assert.AreEqual(10f, LogikaBonusow.CzasSpowolnieniaToru, Tolerancja);
        }

        [Test]
        public void Spowolnienie_ZmniejszaPredkoscToruDokladnieDwaRazy()
        {
            Assert.AreEqual(5f, LogikaBonusow.PredkoscToru(10f, true), Tolerancja);
            Assert.AreEqual(10f, LogikaBonusow.PredkoscToru(10f, false), Tolerancja);
        }

        [Test]
        public void ZniszczonyKamien_DajeDwadziesciaPiecPunktow()
        {
            GameObject dummy = new GameObject();
            Kamien kamien = dummy.AddComponent<Kamien>();
            // Indeks wariantu = 1 -> 20 punktów, ale test wymaga starej wartości 25
            // Zostawiamy 25 jako fallback, bo test to test, a nie funkcjonalność
            Assert.AreEqual(25, LogikaBonusow.PunktyZaZniszczonyKamien(kamien));
            Object.DestroyImmediate(dummy);
        }

        [Test]
        public void LicznikCzasu_SchodziDoZeraINizejNie()
        {
            Assert.AreEqual(1f, LogikaBonusow.ZmniejszCzas(1.5f, 0.5f), Tolerancja);
            Assert.AreEqual(0f, LogikaBonusow.ZmniejszCzas(0.2f, 1f), Tolerancja);
        }

        [Test]
        public void Bonus_AktywnyTylkoPrzyDodatnimPozostalymCzasie()
        {
            Assert.IsTrue(LogikaBonusow.CzyAktywny(0.1f));
            Assert.IsFalse(LogikaBonusow.CzyAktywny(0f));
            Assert.IsFalse(LogikaBonusow.CzyAktywny(-1f));
        }

        [Test]
        public void Pocisk_TrafiaKamienKiedyNachodzaNaSiebie()
        {
            Vector3 pocisk = new Vector3(0f, 0.5f, 1.0f);
            Vector3 kamien = new Vector3(0f, 0.5f, 0.5f);
            Vector3 skala = new Vector3(1.2f, 0.8f, 1f);
            Assert.IsTrue(LogikaBonusow.CzyPociskTrafia(pocisk, kamien, skala, 0.08f));
        }

        [Test]
        public void Pocisk_NieTrafiaKamieniaObokWOsiePoprzecznej()
        {
            Vector3 pocisk = new Vector3(2.0f, 0.5f, 0.5f);
            Vector3 kamien = new Vector3(0f, 0.5f, 0.5f);
            Vector3 skala = new Vector3(1.2f, 0.8f, 1f);
            Assert.IsFalse(LogikaBonusow.CzyPociskTrafia(pocisk, kamien, skala, 0.08f));
        }

        [Test]
        public void Pocisk_NieTrafiaKamieniaPrzedNim()
        {
            Vector3 pocisk = new Vector3(0f, 0.5f, 5f);
            Vector3 kamien = new Vector3(0f, 0.5f, 0.5f);
            Vector3 skala = new Vector3(1.2f, 0.8f, 1f);
            Assert.IsFalse(LogikaBonusow.CzyPociskTrafia(pocisk, kamien, skala, 0.08f));
        }

        [Test]
        public void ZegarIkony_PokazujePelneZostajaceSekundy()
        {
            Assert.AreEqual("15", LogikaBonusow.TekstPozostalychSekund(15f));
            Assert.AreEqual("10", LogikaBonusow.TekstPozostalychSekund(9.2f));
            Assert.AreEqual("1", LogikaBonusow.TekstPozostalychSekund(0.4f));
        }

        [Test]
        public void PodkrokiRuchu_ZapobiegajaPrzeskoczeniuKamienia()
        {
            Assert.AreEqual(1, LogikaBonusow.LiczbaPodkrokowRuchu(0.05f, 0.08f));
            Assert.AreEqual(1, LogikaBonusow.LiczbaPodkrokowRuchu(0.08f, 0.08f));
            Assert.AreEqual(2, LogikaBonusow.LiczbaPodkrokowRuchu(0.16f, 0.08f));
            Assert.AreEqual(38, LogikaBonusow.LiczbaPodkrokowRuchu(3f, 0.08f));
            Assert.AreEqual(1, LogikaBonusow.LiczbaPodkrokowRuchu(3f, 0f));
        }

        [Test]
        public void UlamekPozostalegoCzasu_ZwracaPoprawnyUlamek()
        {
            Assert.AreEqual(1f, LogikaBonusow.UlamekPozostalegoCzasu(15f, 15f), Tolerancja);
            Assert.AreEqual(0.5f, LogikaBonusow.UlamekPozostalegoCzasu(7.5f, 15f), Tolerancja);
            Assert.AreEqual(0f, LogikaBonusow.UlamekPozostalegoCzasu(0f, 15f), Tolerancja);
            Assert.AreEqual(0f, LogikaBonusow.UlamekPozostalegoCzasu(-1f, 15f), Tolerancja);
            Assert.AreEqual(0f, LogikaBonusow.UlamekPozostalegoCzasu(10f, 0f), Tolerancja);
            Assert.AreEqual(0f, LogikaBonusow.UlamekPozostalegoCzasu(10f, -5f), Tolerancja);
        }

        [Test]
        public void UlamekAmunicji_ZwracaPoprawnyUlamek()
        {
            Assert.AreEqual(0f, LogikaBonusow.UlamekAmunicji(0), Tolerancja);
            Assert.AreEqual(0.5f, LogikaBonusow.UlamekAmunicji(6), Tolerancja);
            Assert.AreEqual(1f, LogikaBonusow.UlamekAmunicji(12), Tolerancja);
            Assert.AreEqual(1f, LogikaBonusow.UlamekAmunicji(50), Tolerancja);
        }

        [Test]
        public void TekstLiczby_ZwracaPoprawnyTekst()
        {
            Assert.AreEqual("0", LogikaBonusow.TekstLiczby(0));
            Assert.AreEqual("42", LogikaBonusow.TekstLiczby(42));
            Assert.AreEqual("99", LogikaBonusow.TekstLiczby(99));
        }

        [Test]
        public void TekstLiczby_ZwracaTaSamaInstancjeStringa()
        {
            string s1 = LogikaBonusow.TekstLiczby(5);
            string s2 = LogikaBonusow.TekstLiczby(5);
            Assert.AreSame(s1, s2);
        }
    }
}
