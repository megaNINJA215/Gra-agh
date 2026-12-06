using UnityEngine;
using System.Collections.Generic;
using TMPro;

[CreateAssetMenu(fileName = "HumanQueue", menuName = "GameData/Human Queue")]
public class HumanQueue : ScriptableObject {

    [SerializeField] public Sprite knight;
    [SerializeField] public Sprite child;
    [SerializeField] public Sprite peasant;
    [SerializeField] public Sprite trader;

    public class DataAndObject {
        public HumanData _data;
        public Human _gameObject;
        public DataAndObject(HumanData humanData, Human spawnedHuman) {
            _data = humanData;
            _gameObject = spawnedHuman;
        }
    }


    [SerializeField] private Human human_prefab;
    [SerializeField] private Human human_prefab_big;


    public GameObject human_info_UI;


    [System.NonSerialized] public Queue<DataAndObject> humans = new();
    public IEnumerable<DataAndObject> Humans => humans;

    public void SpawnRandomHuman(Vector2 position, bool isBig) {
        Human spawnedHuman = Instantiate(
            isBig ? human_prefab_big : human_prefab,
            position,
            Quaternion.identity
        );

        HumanData humanData = CreateInstance<HumanData>();

        float[] professionChances = { 0.5f, 0.3f, 0.15f, 0.05f };
        float[] lootQualityChances = { 0.5f, 0.3f, 0.13f, 0.06f, 0.01f };

        humanData._name = "Human " + Random.Range(1, 100);

        humanData._profession = (Profession)WeightedRandom.GetRandom(professionChances);
        humanData._lootQuality = (LootQuality)WeightedRandom.GetRandom(lootQualityChances);

        //TODO: uzależnić te trzy od profesji
        humanData._minSurvivalDays = Random.Range(1, 5);
        humanData._maxSurvivalDays = Random.Range(humanData._minSurvivalDays + 1, 15);
        humanData._survivalProbability = Random.Range(0.0f, 1.0f);

        switch (humanData._profession) {
            case Profession.Knight:
                humanData._sprite = knight;
                break;
            case Profession.Peasant:
                humanData._sprite = peasant;
                break;
            case Profession.Trader:
                humanData._sprite = trader;
                break;
            case Profession.Child:
                humanData._sprite = child;
                break;
        }

        spawnedHuman.name = humanData._name;

        spawnedHuman.Initialize(humanData);

        if (humans.Count == 0) {
            spawnedHuman.isMovingAction += FirstHumanObserver;
        }

        humans.Enqueue(new(humanData, spawnedHuman));
    }


    public bool RemoveFirstHuman(Vector3? targetPosition) {
        if (humans.Count > 0) {
            DataAndObject firstHuman = humans.Dequeue();
            if (firstHuman == null)
                return false;

            firstHuman._gameObject.isMovingAction -= FirstHumanObserver;

            if (targetPosition.HasValue) {
                firstHuman._gameObject.MoveTo(targetPosition.Value);
                firstHuman._gameObject.isMovingAction += (isMoving) => DestroyOnStop(isMoving, firstHuman); ;
            } else {
                Destroy(firstHuman._gameObject.gameObject);
            }


            if (humans.Count > 0) {
                humans.Peek()._gameObject.isMovingAction += FirstHumanObserver;
            }

            return true;
        }
        return false;
    }

    private Human GenerateObjectFromData(HumanData data, Transform firstHumanPosition, Transform spacing, bool isBig, int index) {
        Human spawnedHuman = Instantiate(
            isBig ? human_prefab_big : human_prefab,
            firstHumanPosition.position + spacing.position * index,
            Quaternion.identity
        );

        spawnedHuman.name = data._name;
        spawnedHuman.Initialize(data);

        return spawnedHuman;
    }

    public void StartNewScene(Transform firstHumanPosition, Transform spacing, bool isBig) {
        int index = 0;
        foreach (DataAndObject human in humans) {
            human._gameObject = GenerateObjectFromData(human._data, firstHumanPosition, spacing, isBig, index);
            index++;
        }
        if (humans.Count > 0) {
            humans.Peek()._gameObject.isMovingAction += FirstHumanObserver;
        }
    }

    private void FirstHumanObserver(bool isMoving) {
        if (human_info_UI != null) {
            human_info_UI.SetActive(!isMoving);
            human_info_UI.GetComponentsInChildren<TMP_Text>()[2].text
            = string.Format(
                "*Losowy Dialog*\nImię: {0}\nProfesja: {1}\nLoot: {2}\nDni Przeżycia: {3} - {4}\nSzansa Przeżycia: {5}%",
                humans.Peek()._data._name,
                humans.Peek()._data._profession.ToString(),
                humans.Peek()._data._lootQuality.ToString(),
                humans.Peek()._data._minSurvivalDays,
                humans.Peek()._data._maxSurvivalDays,
                (humans.Peek()._data._survivalProbability * 100).ToString("F2")
            );
        }
    }

    private void DestroyOnStop(bool isMoving, DataAndObject human) {
        if (!isMoving) {
            Destroy(human._gameObject.gameObject);
        }
    }
}

public static class WeightedRandom {
    public static int GetRandom(float[] chances) {
        float random = Random.Range(0f, 1f);

        for (int i = 0; i < chances.Length; i++) {
            random -= chances[i];
            if (random < 0f)
                return i;
        }

        return chances.Length - 1;
    }
}