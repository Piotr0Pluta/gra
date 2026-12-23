using UnityEngine;

// Naklada na szkielet postaci poze wynikajaca z rytmu biegu.
// Kazda klatka przesuwa faze cyklu i ustawia lokalne rotacje stawow,
// wiec lewa/prawa strona ciala pracuja w przeciwfazie, ramiona w
// przeciwfazie do nog, a tulow i glowa stabilizuja sylwetke.
public class AnimacjaBiegacza : MonoBehaviour
{
    public float czestotliwosc = RytmBiegu.DomyslnaCzestotliwosc;
    public float amplitudaUda = RytmBiegu.DomyslnaAmplitudaUda;
    public float amplitudaRamion = RytmBiegu.DomyslnaAmplitudaRamion;
    public float pochylenieTuluvia = 8f;

    private ModelPostaci model;
    private float faza;
    private float bazoweWzniosMiednicy;

    public void UstawModel(ModelPostaci modelPostaci)
    {
        model = modelPostaci;
        if (model != null && model.Korzen != null)
        {
            bazoweWzniosMiednicy = model.Korzen.localPosition.y;
        }
    }

    void Update()
    {
        if (model == null)
        {
            return;
        }

        faza += Time.deltaTime * czestotliwosc;

        float fazaP = faza;
        float fazaL = faza + RytmBiegu.PrzesunieciePolCyklu;

        // Nogi:udo zgina sie w przod i w tyl, kolano tylko do tylu
        UstawKatX(model.UdoP, RytmBiegu.KatUda(fazaP, amplitudaUda));
        UstawKatX(model.PodudzieP, -RytmBiegu.KatKolana(fazaP));
        UstawKatX(model.StopaP, Mathf.Clamp(RytmBiegu.KatKolana(fazaP) * 0.25f, 0f, 25f));

        UstawKatX(model.UdoL, RytmBiegu.KatUda(fazaL, amplitudaUda));
        UstawKatX(model.PodudzieL, -RytmBiegu.KatKolana(fazaL));
        UstawKatX(model.StopaL, Mathf.Clamp(RytmBiegu.KatKolana(fazaL) * 0.25f, 0f, 25f));

        // Ramiona w przeciwfazie do nog tej samej strony
        UstawKatX(model.RamieP, RytmBiegu.KatRamienia(fazaP, amplitudaRamion));
        UstawKatX(model.PrzedramieP, RytmBiegu.KatPrzedramienia(fazaP));

        UstawKatX(model.RamieL, RytmBiegu.KatRamienia(fazaL, amplitudaRamion));
        UstawKatX(model.PrzedramieL, RytmBiegu.KatPrzedramienia(fazaL));

        // Tulow pochylony do przodu, z delikatnym bokowym wahaniem;
        // glowa lekko kompensuje, zeby wzrok byl stabilny
        model.Tors.localRotation = Quaternion.Euler(
            pochylenieTuluvia,
            0f,
            RytmBiegu.PrzechylTuluvia(faza));
        model.Glowa.localRotation = Quaternion.Euler(
            -pochylenieTuluvia * 0.6f,
            0f,
            -RytmBiegu.PrzechylTuluvia(faza) * 0.5f);

        // Pionowy rytm miednicy (bob)
        model.Korzen.localPosition = new Vector3(
            model.Korzen.localPosition.x,
            bazoweWzniosMiednicy + RytmBiegu.WzniosMiednicy(faza),
            model.Korzen.localPosition.z);
    }

    private static void UstawKatX(Transform staw, float katStopni)
    {
        if (staw == null)
        {
            return;
        }

        staw.localRotation = Quaternion.Euler(katStopni, 0f, 0f);
    }
}
