using UnityEngine;

// Budowniczy wizualnej postaci czlowieka z bryl zaokraglonych:
// konczyny z kapsul, dlonie i glowa z kul, tulow jako kapsula,
// stopa jako kapsula ulozona wzdluz dlugosci stopy.
// Kazda kosci ma wlasny obiekt zawiasu (staw) w punkcie obrotu,
// a bryla przesunieta jest o polowe dlugosci segmentu, dzieki czemu
// rotacja stawu wyglada jak ruch prawdziwej konczyny.
// Kolory odpowiadaja ubraniu: koszulka, spodenki, buty, karnacja, wlosy.
public static class BudowaPostaci
{
    // Paleta ubrania postaci
    private static readonly Color KolorKoszulki = new Color(0.16f, 0.50f, 0.90f);
    private static readonly Color KolorSpodenek = new Color(0.95f, 0.55f, 0.12f);
    private static readonly Color KolorButow = new Color(0.13f, 0.13f, 0.16f);
    private static readonly Color KolorKarnacji = new Color(0.87f, 0.67f, 0.52f);
    private static readonly Color KolorWlosow = new Color(0.20f, 0.14f, 0.10f);

    public static ModelPostaci Zbuduj(Transform rodzic)
    {
        Material koszulka = UtworzMaterial("MatKoszulka", KolorKoszulki);
        Material spodenki = UtworzMaterial("MatSpodenki", KolorSpodenek);
        Material buty = UtworzMaterial("MatButy", KolorButow);
        Material karnacja = UtworzMaterial("MatKarnacja", KolorKarnacji);
        Material wlosy = UtworzMaterial("MatWlosy", KolorWlosow);

        // Korzen postaci: miednica okolo 15 cm ponizej srodka gracza,
        // tak aby stopa dochodzila do nawierzchni drogi.
        Transform korzen = Staw("KorzenPostaci", rodzic, new Vector3(0f, -0.15f, 0f));

        // Tulow: zaokraglona miednica (spodenki) + kapsula klatki piersiowej
        Kapsula(korzen, "Miednica", new Vector3(0f, -0.02f, 0f), 0.16f, 0.20f, spodenki);
        Transform tors = Staw("Tors", korzen, new Vector3(0f, 0.08f, 0f));
        Kapsula(tors, "KlatkaPiersiowa", new Vector3(0f, 0.24f, 0.01f), 0.17f, 0.46f, koszulka);

        // Glowa na szyi: kula z czapka wlosow
        Transform glowa = Staw("Glowa", tors, new Vector3(0f, 0.52f, 0f));
        Kula(glowa, "Czaszka", new Vector3(0f, 0.10f, 0.01f), 0.115f, karnacja);
        Kula(glowa, "Wlosy", new Vector3(0f, 0.175f, -0.015f), 0.105f, wlosy);
        Kapsula(glowa, "Szyja", new Vector3(0f, -0.02f, 0f), 0.05f, 0.08f, karnacja);

        ModelPostaci model = new ModelPostaci();
        model.Korzen = korzen;
        model.Tors = tors;
        model.Glowa = glowa;

        model.UdoL = UtworzNoge(korzen, "L", 0.11f, spodenki, karnacja, buty, out model.PodudzieL, out model.StopaL);
        model.UdoP = UtworzNoge(korzen, "P", -0.11f, spodenki, karnacja, buty, out model.PodudzieP, out model.StopaP);

        model.RamieL = UtworzReke(tors, "L", 0.23f, koszulka, karnacja, out model.PrzedramieL);
        model.RamieP = UtworzReke(tors, "P", -0.23f, koszulka, karnacja, out model.PrzedramieP);

        return model;
    }

    private static Transform UtworzNoge(
        Transform korzen,
        string strona,
        float przesuniecieX,
        Material spodenki,
        Material karnacja,
        Material but,
        out Transform podudzie,
        out Transform stopa)
    {
        // Udo w szortach u gory, przechodzi w karnacje podudzia
        Transform stawBiodra = Staw("Udo" + strona, korzen, new Vector3(przesuniecieX, -0.10f, 0f));
        Kapsula(stawBiodra, "UdoBryla" + strona, new Vector3(0f, -0.22f, 0f), 0.075f, 0.44f, spodenki);
        Kapsula(stawBiodra, "UdoKarnacja" + strona, new Vector3(0f, -0.40f, 0f), 0.068f, 0.14f, karnacja);

        Transform stawKolana = Staw("Podudzie" + strona, stawBiodra, new Vector3(0f, -0.44f, 0f));
        Kapsula(stawKolana, "PodudzieBryla" + strona, new Vector3(0f, -0.21f, 0f), 0.062f, 0.42f, karnacja);

        Transform stawStopy = Staw("Stopa" + strona, stawKolana, new Vector3(0f, -0.42f, 0f));
        KapsulaWzdloz(stawStopy, "ButBryla" + strona, new Vector3(0f, -0.045f, 0.055f), 0.062f, 0.27f, but);

        podudzie = stawKolana;
        stopa = stawStopy;
        return stawBiodra;
    }

    private static Transform UtworzReke(
        Transform tors,
        string strona,
        float przesuniecieX,
        Material rekaw,
        Material karnacja,
        out Transform przedramie)
    {
        // Ramie w rekawie koszulki, przedramie i dlon w karnacji
        Transform stawBarku = Staw("Ramie" + strona, tors, new Vector3(przesuniecieX, 0.46f, 0f));
        Kapsula(stawBarku, "RamieBryla" + strona, new Vector3(0f, -0.16f, 0f), 0.058f, 0.32f, rekaw);

        Transform stawLokcia = Staw("Przedramie" + strona, stawBarku, new Vector3(0f, -0.32f, 0f));
        Kapsula(stawLokcia, "PrzedramieBryla" + strona, new Vector3(0f, -0.15f, 0f), 0.050f, 0.30f, karnacja);
        Kula(stawLokcia, "Dlon" + strona, new Vector3(0f, -0.32f, 0f), 0.055f, karnacja);

        przedramie = stawLokcia;
        return stawBarku;
    }

    private static Transform Staw(string nazwa, Transform rodzic, Vector3 pozycjaLokalna)
    {
        var go = new GameObject(nazwa);
        go.transform.SetParent(rodzic, false);
        go.transform.localPosition = pozycjaLokalna;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        return go.transform;
    }

    // Kapsula pionowa: promien r, dlugosc segmentu L (wraz z czapami),
    // srodek w danym punkcie wzgledem zawiasu.
    private static void Kapsula(Transform zawias, string nazwa, Vector3 srodek, float promien, float dlugosc, Material material)
    {
        GameObject bryla = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        bryla.name = nazwa;
        Zniszczenia.Obiekt(bryla.GetComponent<Collider>());
        bryla.transform.SetParent(zawias, false);
        bryla.transform.localPosition = srodek;
        bryla.transform.localRotation = Quaternion.identity;
        bryla.transform.localScale = new Vector3(promien * 2f, dlugosc * 0.5f, promien * 2f);
        bryla.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    // Kapsula ulozona wzdluz osi Z (stopa/przedstopie)
    private static void KapsulaWzdloz(Transform zawias, string nazwa, Vector3 srodek, float promien, float dlugosc, Material material)
    {
        GameObject bryla = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        bryla.name = nazwa;
        Zniszczenia.Obiekt(bryla.GetComponent<Collider>());
        bryla.transform.SetParent(zawias, false);
        bryla.transform.localPosition = srodek;
        bryla.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        bryla.transform.localScale = new Vector3(promien * 2f, dlugosc * 0.5f, promien * 2f);
        bryla.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void Kula(Transform zawias, string nazwa, Vector3 srodek, float promien, Material material)
    {
        GameObject bryla = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bryla.name = nazwa;
        Zniszczenia.Obiekt(bryla.GetComponent<Collider>());
        bryla.transform.SetParent(zawias, false);
        bryla.transform.localPosition = srodek;
        bryla.transform.localRotation = Quaternion.identity;
        bryla.transform.localScale = Vector3.one * (promien * 2f);
        bryla.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static Material UtworzMaterial(string nazwa, Color kolor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        material.name = nazwa;
        material.SetColor("_BaseColor", kolor);
        material.SetColor("_Color", kolor);
        return material;
    }
}
