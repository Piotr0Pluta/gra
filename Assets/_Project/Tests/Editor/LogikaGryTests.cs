using NUnit.Framework;
using UnityEngine;
using Game.Przeszkody;

namespace GRA.Tests
{
    public class LogikaGryTests
    {
        private const float PolSzerokosciGracza = 0.5f;
        private const float PolDlugosciGracza = 0.5f;

        // Gracz stoi w (0, 0), kamienie maja obrys x [-0.6, 0.6], z [24.5, 25.5]
        private static Bounds ObrysKamienia(float srodekX, float srodekZ, float szerokosc, float dlugosc)
        {
            return new Bounds(
                new Vector3(srodekX, 0.5f, srodekZ),
                new Vector3(szerokosc, 0.8f, dlugosc));
        }

        [Test]
        public void Zderzenie_WykryteGdyKamienNachodziNaGracza()
        {
            Bounds kamien = ObrysKamienia(0f, 0f, 1.2f, 1f);
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(kamien, 0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsTrue(wynik);
        }

        [Test]
        public void Zderzenie_NiewykryteGdyKamienMijaGraczaZBoku()
        {
            // Kamien o srodku x = 1.6: obrys x [1.0, 2.2], gracz zajmuje x [-0.5, 0.5]
            Bounds kamien = ObrysKamienia(1.6f, 0f, 1.2f, 1f);
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(kamien, 0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsFalse(wynik);
        }

        [Test]
        public void Zderzenie_NiewykryteGdyKamienDopieroZblizaSie()
        {
            Bounds kamien = ObrysKamienia(0f, 5f, 1.2f, 1f);
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(kamien, 0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsFalse(wynik);
        }

        [Test]
        public void Zderzenie_WykryteGdyKamienDotykaKrawedziaGracza()
        {
            // Kamien zaczyna sie dokladnie przy krawedzi gracza (z = 0.5)
            Bounds kamien = ObrysKamienia(0f, 1f, 1.2f, 1f);
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(kamien, 0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsTrue(wynik);
        }

        [Test]
        public void ZderzenieZTransformem_WykryteGdyKamienNachodziNaGracza()
        {
            // Kamien o skali 1.2 x 1 stojacy na graczu (0, 0)
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(
                new Vector3(0f, 0.5f, 0f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsTrue(wynik);
        }

        [Test]
        public void ZderzenieZTransformem_NiewykryteGdyKamienJeszczeDaleko()
        {
            // Kamien dopiero zbliza sie od dluzszej czesci drogi (z = 50)
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(
                new Vector3(0f, 0.5f, 50f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsFalse(wynik);
        }

        [Test]
        public void ZderzenieZTransformem_NiewykryteGdyKamienMijaGraczaZBoku()
        {
            // Odleglosc w osi X przekracza sume polowek (1.6 > 0.5 + 0.6)
            bool wynik = LogikaGry.CzyZderzenieKamieniaZGraczem(
                new Vector3(1.61f, 0.5f, 0f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsFalse(wynik);
        }

        [Test]
        public void ZderzenieZTransformem_WykryteDopieroPrzySamymGraczu()
        {
            // Granica w osi Z: polowa gracza + polowa kamienia = 1.0
            bool naGraniczy = LogikaGry.CzyZderzenieKamieniaZGraczem(
                new Vector3(0f, 0.5f, 1f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            bool tuZaGranicza = LogikaGry.CzyZderzenieKamieniaZGraczem(
                new Vector3(0f, 0.5f, 1.01f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PolSzerokosciGracza, PolDlugosciGracza);
            Assert.IsTrue(naGraniczy);
            Assert.IsFalse(tuZaGranicza);
        }

        [Test]
        public void Punkty_RosnaZKazdymOminietyKamieniem()
        {
            KonfiguracjaKamieni konfig = ScriptableObject.CreateInstance<KonfiguracjaKamieni>();
            konfig.warianty = new WariantKamienia[3];
            konfig.warianty[0] = new WariantKamienia { punkty = 10 };
            konfig.warianty[1] = new WariantKamienia { punkty = 20 };
            konfig.warianty[2] = new WariantKamienia { punkty = 30 };

            Assert.AreEqual(10, LogikaGry.PunktyZaOminietyKamien(0, 0, konfig));
            Assert.AreEqual(27, LogikaGry.PunktyZaOminietyKamien(7, 1, konfig));

            ScriptableObject.DestroyImmediate(konfig);
        }

        [Test]
        public void TekstPunktow_ZawieraAktualnaLiczbe()
        {
            Assert.AreEqual("Punkty: 0", LogikaGry.TekstPunktow(0));
            Assert.AreEqual("Punkty: 12", LogikaGry.TekstPunktow(12));
        }

        [Test]
        public void UtrataZycia_OdejmujeJednoZycie()
        {
            Assert.AreEqual(2, LogikaGry.UtrataZycia(3));
            Assert.AreEqual(1, LogikaGry.UtrataZycia(2));
        }

        [Test]
        public void UtrataZycia_NieSchodziPonzejZera()
        {
            Assert.AreEqual(0, LogikaGry.UtrataZycia(1));
            Assert.AreEqual(0, LogikaGry.UtrataZycia(0));
        }

        [Test]
        public void KoniecGry_TylkoPrzyZeroZyc()
        {
            Assert.IsFalse(LogikaGry.CzyKoniecGry(3));
            Assert.IsFalse(LogikaGry.CzyKoniecGry(1));
            Assert.IsTrue(LogikaGry.CzyKoniecGry(0));
        }

        [Test]
        public void FormatCzasu_ZgodnyZeWzorcemMinutySekundy()
        {
            Assert.AreEqual("00:07.3", LogikaGry.FormatCzasu(7.3f));
            Assert.AreEqual("01:05.0", LogikaGry.FormatCzasu(65.0f));
            Assert.AreEqual("00:00.0", LogikaGry.FormatCzasu(-5f));
        }

        [Test]
        public void TekstZyc_PokazujePelnaListeSerdelekNaStart()
        {
            string tekst = LogikaGry.TekstZyc(3, 3);
            Assert.AreEqual("Zycia: \u2665 \u2665 \u2665", tekst);
        }

        [Test]
        public void TekstZyc_PokazujeStraconeZyciaJakoKropki()
        {
            string tekst = LogikaGry.TekstZyc(1, 3);
            Assert.AreEqual("Zycia: \u2665 \u00B7 \u00B7", tekst);
        }

        [Test]
        public void TekstZyc_PustaListaPoUtracieWszystkiego()
        {
            string tekst = LogikaGry.TekstZyc(0, 3);
            Assert.AreEqual("Zycia: \u00B7 \u00B7 \u00B7", tekst);
        }
    }
}
