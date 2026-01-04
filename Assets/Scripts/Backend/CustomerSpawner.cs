using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Backend
{
    public class CustomerSpawner : MonoBehaviour
    {
        [Header("Références")]
        public TimeManager timeManager;
        public GameObject customerPrefab;
        public Transform spawnPoint;

        [Header("Configuration")]
        public int maxCustomers = 10;

        // Liste des clients actifs
        public List<GameObject> activeCustomers = new List<GameObject>();

        void Start()
        {
            Debug.Log("CustomerSpawner démarré ✅");
            StartCoroutine(SpawnRoutine());
        }

        // Coroutine principale de spawn
        IEnumerator SpawnRoutine()
        {
            while (true)
            {
                if (activeCustomers.Count < maxCustomers)
                {
                    SpawnCustomer();
                }

                float waitTime = GetSpawnInterval();
                yield return new WaitForSeconds(waitTime);
            }
        }

        // Instancie un client
        void SpawnCustomer()
        {
            // Vérification de sécurité
            if (customerPrefab == null || spawnPoint == null)
            {
                Debug.LogError("CustomerSpawner : Prefab ou SpawnPoint non assigné ❌");
                return;
            }

            Debug.Log("Spawn d'un client 👤");

            GameObject customer = Instantiate(
                customerPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            activeCustomers.Add(customer);
        }

        // Intervalle de spawn selon la période
        float GetSpawnInterval()
        {
            if (timeManager == null)
            {
                Debug.LogWarning("TimeManager non assigné ⚠️");
                return 5f;
            }

            switch (timeManager.CurrentPeriod)
            {
                case TimeManager.DayPeriod.Morning:
                    return Random.Range(15f, 20f);

                case TimeManager.DayPeriod.Noon:
                    return Random.Range(5f, 8f);

                case TimeManager.DayPeriod.Afternoon:
                    return Random.Range(12f, 18f);

                default:
                    return 10f;
            }
        }

        // Retirer un client après service
        public void RemoveCustomer(GameObject customer)
        {
            if (activeCustomers.Contains(customer))
                activeCustomers.Remove(customer);

            Destroy(customer);
        }
    }
}
