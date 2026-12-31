using UnityEngine;
using Game.Progression;
using Game.Appearance;

namespace Game.SkateShop.Character
{
    public class SkaterAppearance : MonoBehaviour
    {
        [SerializeField] private SkaterLoadoutView loadoutView;

        private ShopCatalog _catalogCache;

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            _catalogCache = PlayerProfile.Catalog;
            ApplyCurrentProfile();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            _catalogCache = PlayerProfile.Catalog;
            ApplyCurrentProfile();
        }

        private void ApplyCurrentProfile()
        {
            if (_catalogCache == null || loadoutView == null)
                return;

            PlayerProfileData data = PlayerProfile.Data;

            // Resolve loadout using LoadoutResolver
            LoadoutSelection selection = new LoadoutSelection();
            LoadoutResolver.Resolve(data, _catalogCache, ref selection);

            // Delegate to SkaterLoadoutView
            loadoutView.Apply(in selection);
        }
    }
}
