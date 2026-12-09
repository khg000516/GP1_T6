using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationEventRelay : MonoBehaviour
{
    private PlayerController playerController;

    private void Awake()
    {
        // 부모에서 PlayerController 검색
        // 여기서는 찾지 못해도 오류를 출력하지 않음
        playerController = GetComponentInParent<PlayerController>();
    }

    private PlayerController GetPlayerController()
    {
        // 아직 찾지 못했다면 다시 검색
        if (playerController == null)
        {
            playerController = GetComponentInParent<PlayerController>();
        }

        return playerController;
    }

    public void EnableWeaponCollider()
    {
        PlayerController controller = GetPlayerController();

        if (controller != null)
        {
            controller.EnableWeaponCollider();
        }
        else
        {
            Debug.LogError(
                "PlayerController를 찾을 수 없습니다.",
                gameObject
            );
        }
    }

    public void DisableWeaponCollider()
    {
        PlayerController controller = GetPlayerController();

        if (controller != null)
        {
            controller.DisableWeaponCollider();
        }
        else
        {
            Debug.LogError(
                "PlayerController를 찾을 수 없습니다.",
                gameObject
            );
        }
    }

    // 원거리 투사체 발사
    public void FireRangedProjectile()
    {
        PlayerController controller = GetPlayerController();

        if (controller != null)
            controller.FireRangedProjectile();
        else
            Debug.LogError("PlayerController를 찾을 수 없습니다.");
    }
}
