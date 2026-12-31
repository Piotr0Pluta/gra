using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Progression;

namespace Game.SkateShop.UI
{
    public class EquipmentPanel : MonoBehaviour
    {
        [SerializeField] private ToggleGroup toggleGroup;
        
        [Header("Tab Buttons")]
        [SerializeField] private Button hatTabButton;
        [SerializeField] private Button shirtTabButton;
        [SerializeField] private Button pantsTabButton;
        [SerializeField] private Button shoesTabButton;
        [SerializeField] private Button boardTabButton;
        
        [Header("Card Pool")]
        [SerializeField] private EquipmentCard cardPrefab;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private int poolSize = 12;
        
        [Header("Safe Area")]
        [SerializeField] private RectTransform safeAreaContainer;

        private Dictionary<EquipmentSlot, EquipmentCard[]> _cardsBySlot;
        private List<EquipmentCard> _cardPool;
        private EquipmentSlot _currentSlot = EquipmentSlot.Hat;

        private void Awake()
        {
            _cardsBySlot = new Dictionary<EquipmentSlot, EquipmentCard[]>
            {
                { EquipmentSlot.Hat, new EquipmentCard[0] },
                { EquipmentSlot.Shirt, new EquipmentCard[0] },
                { EquipmentSlot.Pants, new EquipmentCard[0] },
                { EquipmentSlot.Shoes, new EquipmentCard[0] },
                { EquipmentSlot.Board, new EquipmentCard[0] }
            };
            
            InitializeCardPool();
            SetupTabButtons();
            ApplySafeArea();
        }

        private void InitializeCardPool()
        {
            _cardPool = new List<EquipmentCard>(poolSize);
            
            for (int i = 0; i < poolSize; i++)
            {
                GameObject cardObj = Instantiate(cardPrefab.gameObject, cardContainer);
                EquipmentCard card = cardObj.GetComponent<EquipmentCard>();
                cardObj.SetActive(false);
                _cardPool.Add(card);
            }
        }

        private void SetupTabButtons()
        {
            if (hatTabButton != null) hatTabButton.onClick.AddListener(() => SelectTab(EquipmentSlot.Hat));
            if (shirtTabButton != null) shirtTabButton.onClick.AddListener(() => SelectTab(EquipmentSlot.Shirt));
            if (pantsTabButton != null) pantsTabButton.onClick.AddListener(() => SelectTab(EquipmentSlot.Pants));
            if (shoesTabButton != null) shoesTabButton.onClick.AddListener(() => SelectTab(EquipmentSlot.Shoes));
            if (boardTabButton != null) boardTabButton.onClick.AddListener(() => SelectTab(EquipmentSlot.Board));
        }

        private void ApplySafeArea()
        {
            if (safeAreaContainer == null) return;
            
            Rect safeArea = Screen.safeArea;
            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;
            
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;
            
            safeAreaContainer.anchorMin = anchorMin;
            safeAreaContainer.anchorMax = anchorMax;
        }

        private void SelectTab(EquipmentSlot slot)
        {
            _currentSlot = slot;
            RefreshCards();
        }

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            RefreshCards();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            RefreshCards();
        }

        private void RefreshCards()
        {
            ShopCatalog catalog = PlayerProfile.Catalog;
            if (catalog == null || catalog.equipment == null)
                return;

            // Group equipment by slot
            Dictionary<EquipmentSlot, List<EquipmentDefinition>> equipmentBySlot =
                new Dictionary<EquipmentSlot, List<EquipmentDefinition>>();

            for (int i = 0; i < catalog.equipment.Length; i++)
            {
                EquipmentDefinition eq = catalog.equipment[i];
                if (eq == null) continue;

                if (!equipmentBySlot.ContainsKey(eq.slot))
                    equipmentBySlot[eq.slot] = new List<EquipmentDefinition>();
                equipmentBySlot[eq.slot].Add(eq);
            }

            // Get equipment for current slot
            if (!equipmentBySlot.ContainsKey(_currentSlot))
            {
                HideAllCards();
                return;
            }

            List<EquipmentDefinition> slotEquipment = equipmentBySlot[_currentSlot];
            int count = slotEquipment.Count;
            
            // Ensure we have enough cards in pool
            if (count > _cardPool.Count)
            {
                int needed = count - _cardPool.Count;
                for (int i = 0; i < needed; i++)
                {
                    GameObject cardObj = Instantiate(cardPrefab.gameObject, cardContainer);
                    EquipmentCard card = cardObj.GetComponent<EquipmentCard>();
                    cardObj.SetActive(false);
                    _cardPool.Add(card);
                }
            }

            // Hide all cards first
            HideAllCards();

            // Activate and initialize cards for current slot
            for (int i = 0; i < count; i++)
            {
                EquipmentCard card = _cardPool[i];
                card.gameObject.SetActive(true);
                card.Initialize(slotEquipment[i], _currentSlot);
            }
        }

        private void HideAllCards()
        {
            for (int i = 0; i < _cardPool.Count; i++)
            {
                _cardPool[i].gameObject.SetActive(false);
            }
        }
    }
}
