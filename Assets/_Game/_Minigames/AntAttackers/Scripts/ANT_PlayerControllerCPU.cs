using UnityEngine;
using System.Collections;

[RequireComponent(typeof(ANT_PlayerController))]
public class ANT_PlayerControllerCPU : MonoBehaviour
{
    // Variables Needed
    private ANT_PlayerController controller;

    // Variables for Left Stick input
    private Vector3 targetPosition;
    private readonly float distanceBuffer = 1f;

    // Variables for 'A' Button input
    private Coroutine actionCoroutine;

    [Header("Computer Behavior")] 
    [Range(0.1f, 1.0f)]
    public float delayBetweenHammers = 0.5f;
    [Range(0.1f, 1.0f)]
    public float delayBetweenHammersVariation = 0.1f;

    private void Awake()
    {
        controller = GetComponent<ANT_PlayerController>();
    }

    private void Start()
    {
        SetMovementInput();
    }

    private void Update()
    {
        if (!MG_GameManager.Instance.gamePlaying) 
            return;

        SetMovementInput();
        SetActionInput();
    }

    private void SetMovementInput()
    {
        Vector3 toTarget = targetPosition - transform.position;

        if (toTarget.magnitude > distanceBuffer)
        {
            Vector3 direction = toTarget.normalized;
            Vector2 leftStickInput = new(direction.x, direction.z);
            controller.SetLeftStickInput(leftStickInput);
        }
        else
        {
            float newX = Random.Range(-controller.rangeX, controller.rangeX);
            float newY = Random.Range(controller.rangeYBottom, controller.rangeYTop);
            targetPosition = new Vector3(newX, transform.position.y, newY);
            controller.SetLeftStickInput(Vector2.zero);
        }
    }

    private void SetActionInput()
    {
        // "Press" the 'A' button at random time intervals
        actionCoroutine ??= StartCoroutine(ActionInputCoroutine());
    }
    IEnumerator ActionInputCoroutine()
    {
        yield return new WaitForSeconds(Random.Range
            (delayBetweenHammers, delayBetweenHammers + delayBetweenHammersVariation));
        controller.SetActionInput(true);

        yield return new WaitUntil(() => controller.GetActionInputState() == false);
        actionCoroutine = null;
    }
}