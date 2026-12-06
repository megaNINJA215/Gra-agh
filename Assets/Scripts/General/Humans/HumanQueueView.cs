using System.Collections;
using UnityEngine;

public class HumanQueueView : MonoBehaviour {
    [Header("Queue")]
    [SerializeField] private HumanQueue humanQueue;

    [Header("Positions")]
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private Transform acceptedPosition;
    [SerializeField] private Transform deniedPosition;
    [SerializeField] private Transform firstHumanPosition;
    [SerializeField] private Transform spacing;
    [SerializeField] private bool isBig;

    [Header("UI")]
    [SerializeField] private GameObject human_info_UI;

    TimeManagement.RandomizedAction new_action;

    private void Start() {
        new_action = new(1, 4);
        new_action.randomizedEvent.AddListener(() => SpawnRandomHuman());
        new_action.randomizedEvent.AddListener(() => new_action.PickRandomizedTime());
        TimeManagement.Instance.randomized_actions.Add(new_action);

        humanQueue.StartNewScene(firstHumanPosition, spacing, isBig);
        if (human_info_UI != null) {
            humanQueue.human_info_UI = human_info_UI;
            human_info_UI.SetActive(humanQueue.humans.Count != 0);
        }
    }

    private void OnDestroy() {
        TimeManagement.Instance.randomized_actions.Remove(new_action);
    }

    public void SpawnRandomHuman() {
        if (humanQueue.humans.Count >= 10) {
            return;
        }

        humanQueue.SpawnRandomHuman(spawnPosition.position, isBig);
        UpdateQueue();
    }

    public void RemoveFirstHuman() {
        if (humanQueue.RemoveFirstHuman(null)) {
            UpdateQueue();
        }
    }

    public void denyFirstHuman() {
        if (humanQueue.RemoveFirstHuman(deniedPosition.position)) {
            UpdateQueue();
        }
    }

    public void acceptFirstHuman() {
        if (humanQueue.RemoveFirstHuman(acceptedPosition.position)) {
            UpdateQueue();
        }
    }

    private void UpdateQueue() {
        int index = 0;

        foreach (HumanQueue.DataAndObject human in humanQueue.Humans) {
            Vector3 targetPosition = firstHumanPosition.position + spacing.position * index;

            human._gameObject.MoveTo(targetPosition);

            index++;
        }
    }
}
