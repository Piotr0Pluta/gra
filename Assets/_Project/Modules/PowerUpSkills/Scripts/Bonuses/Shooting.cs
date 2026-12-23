using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Game.Obstacles;

// Shooting from pistol bonus: tap/click shoots projectile
// in front of player (toward incoming stones). Projectile destroys
// stone on hit, and player gets bonus points.
public class Shooting : MonoBehaviour
{
    [FormerlySerializedAs("predkoscPocisku")]
    public float projectileSpeed = 30f;
    [FormerlySerializedAs("promienPocisku")]
    public float projectileRadius = 0.08f;
    [FormerlySerializedAs("zZniknieciaPocisku")]
    public float zDespawn = 70f;

    private PlayerMovement player;
    private readonly List<Transform> projectiles = new List<Transform>();

    void Start()
    {
        player = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (player == null || player.GameOver || Time.timeScale <= 0f)
        {
            return;
        }

        if (FireShot())
        {
            FireProjectile();
        }

        MoveProjectiles();
    }

    private static bool FireShot()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void FireProjectile()
    {
        if (player.Bonuses == null || !player.Bonuses.TryDispenseRound())
        {
            return;
        }

        GameObject projectileGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destruction.DestroyObject(projectileGO.GetComponent<Collider>());
        projectileGO.name = "Projectile";
        projectileGO.tag = "Projectile";

        Vector3 position = transform.position + new Vector3(0f, 0.1f, 0.8f);
        projectileGO.transform.position = position;
        projectileGO.transform.localScale = Vector3.one * (projectileRadius * 2f);

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        Color projectileColor = new Color(0.95f, 0.8f, 0.2f);
        material.SetColor("_BaseColor", projectileColor);
        material.SetColor("_Color", projectileColor);
        projectileGO.GetComponent<MeshRenderer>().sharedMaterial = material;

        projectiles.Add(projectileGO.transform);
    }

    private void MoveProjectiles()
    {
        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            Transform projectile = projectiles[i];
            if (projectile == null)
            {
                projectiles.RemoveAt(i);
                continue;
            }

            // Movement divided into sub-steps shorter than hit radius,
            // so projectile doesn't skip over stone in long frame.
            float distance = projectileSpeed * Time.deltaTime;
            int substeps = BonusLogic.MovementSubstepCount(distance, projectileRadius);
            Vector3 direction = Vector3.forward * (distance / substeps);

            bool destroyed = false;
            for (int step = 0; step < substeps && !destroyed; step++)
            {
                projectile.position += direction;

                if (HitStone(projectile.position))
                {
                    Destruction.DestroyObject(projectile.gameObject);
                    projectiles.RemoveAt(i);
                    destroyed = true;
                }
            }

            if (destroyed)
            {
                continue;
            }

            if (projectile.position.z >= zDespawn)
            {
                Destruction.DestroyObject(projectile.gameObject);
                projectiles.RemoveAt(i);
            }
        }
    }

    private bool HitStone(Vector3 projectilePosition)
    {
        for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
        {
            Stone stone = StoneRegistry.Active[i];
            if (stone == null)
            {
                continue;
            }

            if (BonusLogic.IsProjectileHit(
                    projectilePosition,
                    stone.ColliderCenter,
                    stone.ColliderSize,
                    projectileRadius))
            {
                stone.Release();
                player.AddPointsForDestroyedStone(stone);
                return true;
            }
        }

        return false;
    }
}
