using System.Collections.Generic;
using UnityEngine;
using Game.Progression;

namespace Game.SkateShop.UI
{
    public class SkillPanel : MonoBehaviour
    {
        [SerializeField] private SkillRow[] skillRows;

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            RefreshRows();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            RefreshRows();
        }

        private void RefreshRows()
        {
            if (skillRows == null || skillRows.Length == 0)
                return;

            ShopCatalog catalog = PlayerProfile.Catalog;
            if (catalog == null || catalog.skills == null)
                return;

            // Map SkillType to rows by their index
            SkillType[] types = { SkillType.Speed, SkillType.Strength, SkillType.Jump };
            for (int i = 0; i < skillRows.Length && i < types.Length; i++)
            {
                SkillType type = types[i];
                SkillDefinition def = null;
                for (int j = 0; j < catalog.skills.Length; j++)
                {
                    if (catalog.skills[j] != null && catalog.skills[j].type == type)
                    {
                        def = catalog.skills[j];
                        break;
                    }
                }

                if (skillRows[i] != null && def != null)
                {
                    skillRows[i].Initialize(type, def);
                }
            }
        }
    }
}
