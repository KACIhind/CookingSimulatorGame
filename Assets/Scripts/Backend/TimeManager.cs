using UnityEngine;

namespace Backend
{
    public class TimeManager : MonoBehaviour
    {
        // Périodes de la journée
        public enum DayPeriod
        {
            Morning,
            Noon,
            Afternoon
        }

        [Header("Temps du jeu")]
        // Heure actuelle (commence à 6h)
        public float currentHour = 6f;

        // 1 minute réelle = 1 heure de jeu
        public float timeScale = 1f;

        // Période actuelle
        public DayPeriod CurrentPeriod { get; private set; }

        void Start()
        {
            Debug.Log("TimeManager démarré ✅");
        }

        void Update()
        {
            // Avancement du temps
            currentHour += Time.deltaTime * timeScale;

            // Clamp entre 6h et 18h
            currentHour = Mathf.Clamp(currentHour, 6f, 18f);

            UpdatePeriod();
        }

        // Mise à jour de la période selon l'heure
        void UpdatePeriod()
        {
            if (currentHour < 11f)
                CurrentPeriod = DayPeriod.Morning;
            else if (currentHour < 15f)
                CurrentPeriod = DayPeriod.Noon;
            else
                CurrentPeriod = DayPeriod.Afternoon;
        }
    }
}
