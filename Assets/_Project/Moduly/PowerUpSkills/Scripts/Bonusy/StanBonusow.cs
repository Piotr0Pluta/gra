using UnityEngine;

// Aktualny stan bonusow gracza: amunicja pistoletu oraz pozostaly czas
// ochrony zycia i spowolnienia toru. Skladaja sie tu wszystkie efekty
// podniesionych bonusow i stad odczytuja je strzelanie, spawner kamieni
// oraz ikony w HUD.
public class StanBonusow : MonoBehaviour
{
    public int Amunicja { get; private set; }
    public float PozostalyCzasOchrony { get; private set; }
    public float PozostalyCzasSpowolnienia { get; private set; }
    public float CzasMaksymalnyOchrony { get; private set; }
    public float CzasMaksymalnySpowolnienia { get; private set; }

    public bool OchronaAktywna
    {
        get { return LogikaBonusow.CzyAktywny(PozostalyCzasOchrony); }
    }

    public bool SpowolnienieAktywne
    {
        get { return LogikaBonusow.CzyAktywny(PozostalyCzasSpowolnienia); }
    }

    public bool PistoletAktywny
    {
        get { return Amunicja > 0; }
    }

    void Start()
    {
        ResetStanu();
    }

    public void ResetStanu()
    {
        Amunicja = 0;
        PozostalyCzasOchrony = 0f;
        PozostalyCzasSpowolnienia = 0f;
        CzasMaksymalnyOchrony = 0f;
        CzasMaksymalnySpowolnienia = 0f;
    }

    public void PodniesBonus(TypBonusu typ)
    {
        switch (typ)
        {
            case TypBonusu.Pistolet:
                Amunicja = LogikaBonusow.DodajAmunicje(Amunicja);
                break;

            case TypBonusu.OchronaZycia:
                float czasOchrony = LogikaBonusow.CzasOchronyZycia;
                if (PozostalyCzasOchrony > 0f)
                {
                    PozostalyCzasOchrony += czasOchrony;
                    CzasMaksymalnyOchrony += czasOchrony;
                }
                else
                {
                    PozostalyCzasOchrony = czasOchrony;
                    CzasMaksymalnyOchrony = czasOchrony;
                }
                break;

            case TypBonusu.Spowolnienie:
                float czasSpowolnienia = LogikaBonusow.CzasSpowolnieniaToru;
                if (PozostalyCzasSpowolnienia > 0f)
                {
                    PozostalyCzasSpowolnienia += czasSpowolnienia;
                    CzasMaksymalnySpowolnienia += czasSpowolnienia;
                }
                else
                {
                    PozostalyCzasSpowolnienia = czasSpowolnienia;
                    CzasMaksymalnySpowolnienia = czasSpowolnienia;
                }
                break;
        }
    }

    public bool ProbojWydacNaboj()
    {
        if (!PistoletAktywny)
        {
            return false;
        }

        Amunicja = LogikaBonusow.ZuzyjNaboj(Amunicja);
        return true;
    }

    public float MnoznikPredkosciToru(bool spowolnienieAktywne)
    {
        return spowolnienieAktywne ? LogikaBonusow.MnoznikSpowolnienia : 1f;
    }

    void Update()
    {
        PozostalyCzasOchrony = LogikaBonusow.ZmniejszCzas(PozostalyCzasOchrony, Time.deltaTime);
        PozostalyCzasSpowolnienia = LogikaBonusow.ZmniejszCzas(PozostalyCzasSpowolnienia, Time.deltaTime);
    }
}
