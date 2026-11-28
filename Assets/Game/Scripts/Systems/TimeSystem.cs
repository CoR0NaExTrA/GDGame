using UnityEngine;

public class TimeSystem : MonoBehaviour
{
    private const int EnergyPerPeriod = 100;

    public bool SpendEnergy(int amount)
    {
        if (GameSession.Instance == null || amount < 0) return false;

        GameSession session = GameSession.Instance;
        int day = session.Day;
        TimePeriod period = session.Period;
        int energy = session.Energy - amount;

        while (energy <= 0)
        {
            if (period == TimePeriod.Day)
            {
                period = TimePeriod.Night;
                UIManager.ShowToast("Наступила ночь");
            }
            else
            {
                period = TimePeriod.Day;
                day++;
                UIManager.ShowToast("Наступил день " + day);
            }
            energy += EnergyPerPeriod;
        }

        session.SetTime(energy, day, period);
        return true;
    }

    /// <summary>Метод для вызова из UnityEvent в инспекторе.</summary>
    public void SpendEnergyEvent(int amount)
    {
        SpendEnergy(amount);
    }
}
