using UnityEngine;

// Sklada wizualna postac gracza: chowa pierwotna kapsule, buduje szkielet
// czlowieka (BudowaPostaci) i podpina animacje biegu (AnimacjaBiegacza).
// Reszta gry (RuchGracza, zycia, kamienie) dziala dalej na tym samym
// obiekcie "Gracz" - postac jest tylko warstwa wizualna.
public class PostacGracza : MonoBehaviour
{
    public bool ukryjKapsule = true;

    private ModelPostaci model;
    private AnimacjaBiegacza animacja;

    void Start()
    {
        Renderer[] stareRenderery = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in stareRenderery)
        {
            if (renderer.transform == transform)
            {
                renderer.enabled = !ukryjKapsule;
            }
        }

        model = BudowaPostaci.Zbuduj(transform);

        animacja = gameObject.AddComponent<AnimacjaBiegacza>();
        animacja.UstawModel(model);
    }

    // Dostep dla przyszlych, bardziej zlozonych zachowan (skok, zwrot...)
    public ModelPostaci DajModel()
    {
        return model;
    }

    public AnimacjaBiegacza DajAnimacje()
    {
        return animacja;
    }
}
