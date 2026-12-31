using UnityEngine;
using Game.Progression;

namespace Game.Appearance
{
    public class SkaterLoadoutView : MonoBehaviour
    {
        [SerializeField] private SkinnedMeshRenderer bodyRenderer = null;
        
        [Header("Body Material Slots")]
        [SerializeField] private int skinMaterialIndex = 0;
        [SerializeField] private int shirtMaterialIndex = 1;
        [SerializeField] private int pantsMaterialIndex = 2;
        [SerializeField] private int shoesMaterialIndex = 3;
        
        [Header("Hat Slot")]
        [SerializeField] private MeshFilter hatFilter = null;
        [SerializeField] private MeshRenderer hatRenderer = null;
        
        [Header("Board Slot")]
        [SerializeField] private MeshFilter boardFilter = null;
        [SerializeField] private MeshRenderer boardRenderer = null;
        
        // Cached materials array to avoid allocations
        private Material[] cachedMaterials = null;
        
        private void Awake()
        {
            CacheMaterials();
        }
        
        private void CacheMaterials()
        {
            if (bodyRenderer != null)
            {
                // Use sharedMaterials to avoid instantiating
                cachedMaterials = bodyRenderer.sharedMaterials;
            }
        }
        
        public void Apply(in LoadoutSelection selection)
        {
            
            ApplyBodyMaterials(selection);
            ApplyHat(selection);
            ApplyBoard(selection);
        }
        
        private void ApplyBodyMaterials(in LoadoutSelection selection)
        {
            // Apply moze zostac wywolane przed Awake() tego komponentu (OnEnable innego obiektu).
            if (cachedMaterials == null)
                CacheMaterials();

            if (bodyRenderer == null || cachedMaterials == null || cachedMaterials.Length == 0)
                return;
            
            // Create local copy of indices to ensure they're within bounds
            int skinIdx = skinMaterialIndex;
            int shirtIdx = shirtMaterialIndex;
            int pantsIdx = pantsMaterialIndex;
            int shoesIdx = shoesMaterialIndex;
            
            // Ensure indices are valid
            if (skinIdx < 0 || skinIdx >= cachedMaterials.Length ||
                shirtIdx < 0 || shirtIdx >= cachedMaterials.Length ||
                pantsIdx < 0 || pantsIdx >= cachedMaterials.Length ||
                shoesIdx < 0 || shoesIdx >= cachedMaterials.Length)
            {
                Debug.LogWarning($"[SkaterLoadoutView] Material indices out of bounds. Cached materials count: {cachedMaterials.Length}");
                return;
            }
            
            // Apply skin material
            if (selection.Hat?.bonusStat == SkillType.Speed) // Example check, hat doesn't affect skin
            {
                // Skin is fixed, keep current material
            }
            
            // Apply shirt material
            if (selection.Shirt?.material != null)
            {
                cachedMaterials[shirtIdx] = selection.Shirt.material;
            }
            
            // Apply pants material
            if (selection.Pants?.material != null)
            {
                cachedMaterials[pantsIdx] = selection.Pants.material;
            }
            
            // Apply shoes material
            if (selection.Shoes?.material != null)
            {
                cachedMaterials[shoesIdx] = selection.Shoes.material;
            }
            
            // Apply the updated materials array using sharedMaterials to avoid instantiation
            bodyRenderer.sharedMaterials = cachedMaterials;
        }
        
        private void ApplyHat(in LoadoutSelection selection)
        {
            if (hatFilter == null || hatRenderer == null)
                return;
            
            if (selection.Hat == null)
            {
                hatRenderer.enabled = false;
                return;
            }
            
            if (selection.Hat.mesh != null)
            {
                hatFilter.sharedMesh = selection.Hat.mesh;
            }
            
            if (selection.Hat.material != null)
            {
                hatRenderer.sharedMaterial = selection.Hat.material;
            }
            
            hatRenderer.enabled = true;
        }
        
        private void ApplyBoard(in LoadoutSelection selection)
        {
            if (boardFilter == null || boardRenderer == null)
                return;
            
            if (selection.Board == null)
                return;
            
            if (selection.Board.mesh != null)
            {
                boardFilter.sharedMesh = selection.Board.mesh;
            }
            
            if (selection.Board.material != null)
            {
                boardRenderer.sharedMaterial = selection.Board.material;
            }
        }
        
        /// <summary>
        /// Przekierowuje slot pojazdu na zewnetrzny renderer (np. PF_Skateboard gracza).
        /// </summary>
        public void SetBoardTarget(MeshFilter filter, MeshRenderer meshRenderer)
        {
            boardFilter = filter;
            boardRenderer = meshRenderer;
        }

        // Editor validation
        private void OnValidate()
        {
            if (bodyRenderer != null)
            {
                // Clamp material indices to prevent out of bounds errors
                skinMaterialIndex = Mathf.Clamp(skinMaterialIndex, 0, 15);
                shirtMaterialIndex = Mathf.Clamp(shirtMaterialIndex, 0, 15);
                pantsMaterialIndex = Mathf.Clamp(pantsMaterialIndex, 0, 15);
                shoesMaterialIndex = Mathf.Clamp(shoesMaterialIndex, 0, 15);
            }
        }
        
        // Public getters for testing and debugging
        public SkinnedMeshRenderer BodyRenderer => bodyRenderer;
        public Material[] CachedMaterials => cachedMaterials;
        public bool HasCachedMaterials => cachedMaterials != null && cachedMaterials.Length > 0;
    }
}