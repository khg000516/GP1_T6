using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacterLoader : MonoBehaviour
{
    [Header("Character Prefabs")]
    [SerializeField] private GameObject warriorPrefab;
    [SerializeField] private GameObject archerPrefab;
    [SerializeField] private GameObject wizardPrefab;

    [Header("Visual References")]
    [SerializeField] private Transform characterVisualParent;
    [SerializeField] private GameObject defaultVisualRoot;
    [SerializeField] private GameObject defaultShadow;

    private void Start()
    {
        LoadSelectedCharacter();
    }

    private void LoadSelectedCharacter()
    {
        // 선택한 캐릭터 이름 가져오기
        string selectedCharacter =
            PlayerPrefs.GetString("SelectedCharacter", "Warrior");

        GameObject selectedPrefab = null;

        // 캐릭터 이름에 따라 프리팹 결정
        if (selectedCharacter == "Warrior")
        {
            selectedPrefab = warriorPrefab;
        }
        else if (selectedCharacter == "Archer")
        {
            selectedPrefab = archerPrefab;
        }
        else if (selectedCharacter == "Mage")
        {
            selectedPrefab = wizardPrefab;
        }

        if (selectedPrefab == null)
        {
            Debug.LogError(
                "캐릭터 프리팹을 찾을 수 없습니다: " + selectedCharacter
            );
            return;
        }

        // 캐릭터 프리팹 생성
        GameObject character = Instantiate(
            selectedPrefab,
            characterVisualParent
        );

        character.name = selectedPrefab.name;

        // 부모 기준 위치 초기화
        character.transform.localPosition = Vector3.zero;
        character.transform.localRotation = Quaternion.identity;
        character.transform.localScale = Vector3.one;

        // 생성된 캐릭터의 Animator 검색
        Animator characterAnimator =
            character.GetComponentInChildren<Animator>(true);

        if (characterAnimator == null)
        {
            Debug.LogError("캐릭터 프리팹에 Animator가 없습니다.");
            Destroy(character);
            return;
        }

        // 기존 플레이어 외형 비활성화
        if (defaultVisualRoot != null)
        {
            defaultVisualRoot.SetActive(false);
        }

        if (defaultShadow != null)
        {
            defaultShadow.SetActive(false);
        }

        // 기존 MainCharacter Animator 비활성화
        Animator defaultAnimator = GetComponent<Animator>();

        if (defaultAnimator != null)
        {
            defaultAnimator.enabled = false;
        }

        // 새로운 Animator를 각 시스템에 전달
        PlayerController playerController =
            GetComponent<PlayerController>();

        PlayerHealth playerHealth =
            GetComponent<PlayerHealth>();

        Knockback knockback =
            GetComponent<Knockback>();

        if (playerController != null)
        {
            playerController.SetAnimator(characterAnimator);
        }

        if (playerHealth != null)
        {
            playerHealth.SetAnimator(characterAnimator);
        }

        if (knockback != null)
        {
            knockback.SetAnimator(characterAnimator);
        }

        Debug.Log(
            "캐릭터 적용 완료: " + selectedCharacter
        );
    }
}