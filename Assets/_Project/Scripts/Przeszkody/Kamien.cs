using UnityEngine;

namespace Game.Przeszkody
{
    /// <summary>
    /// Komponent na korzeniu prefabu kamienia. Cache'uje Transform, BoxCollider i dziecko Model,
    /// udostępnia dane kolizji oraz mechanizm zwrotu do puli.
    /// </summary>
    public class Kamien : MonoBehaviour
    {
        [SerializeField]
        private int _indeksWariantu;
        private int _punkty;

        private Transform _transform;
        private Transform _model;
        private BoxCollider _boxCollider;
        private System.Action<Kamien> _callbackZwolnij;

        public Transform Transform => _transform;
        public Transform Model => _model;
        public BoxCollider BoxCollider => _boxCollider;
        public int IndeksWariantu => _indeksWariantu;
        public int Punkty => _punkty;

        /// <summary>
        /// Środek kolizji w przestrzeni świata (position + center collidera).
        /// </summary>
        public Vector3 SrodekKolizji => _transform.position + _boxCollider.center;

        /// <summary>
        /// Rozmiar kolizji (size collidera, korzeń ma skalę 1).
        /// </summary>
        public Vector3 RozmiarKolizji => _boxCollider.size;

        /// <summary>
        /// Ustawia indeks wariantu, punkty oraz callback zwalniania. Wywoływane raz przez spawner przy tworzeniu kamienia.
        /// </summary>
        public void Inicjalizuj(int indeksWariantu, int punkty, System.Action<Kamien> callbackZwolnij)
        {
            _indeksWariantu = indeksWariantu;
            _punkty = punkty;
            _callbackZwolnij = callbackZwolnij;
        }

        /// <summary>
        /// Oddaje kamień do puli spawnera.
        /// </summary>
        public void Zwolnij()
        {
            _callbackZwolnij?.Invoke(this);
        }

        private void Awake()
        {
            _transform = transform;
            _model = _transform.Find("Model");
            _boxCollider = GetComponent<BoxCollider>();
        }
    }
}
