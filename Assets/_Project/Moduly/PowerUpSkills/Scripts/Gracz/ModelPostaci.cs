using UnityEngine;

// Referencje na "kosci" postaci gracza. BudowaPostaci wypelnia te pola,
// a AnimacjaBiegacza uzywa ich do nakladania poz w kazdej klatce.
// To jest punkt rozszerzen: nowe elementy (np. dlonie, kaptur) dokladamy
// tutaj i w budowniczym, bez zmian w logice animacji.
public class ModelPostaci
{
    public Transform Korzen; // miednica postaci (ruch w pionie - bob)

    public Transform Tors;   // klatka piersiowa
    public Transform Glowa;  // szyja/glowa

    public Transform UdoL;        public Transform UdoP;
    public Transform PodudzieL;   public Transform PodudzieP;
    public Transform StopaL;      public Transform StopaP;

    public Transform RamieL;      public Transform RamieP;
    public Transform PrzedramieL; public Transform PrzedramieP;
}
