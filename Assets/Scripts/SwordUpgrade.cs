using UnityEngine;

// Ordinea contează: e ordinea upgrade-urilor (verde → nivel 2, albastru → 3, mov → 4, roșu → 5)
public enum GemColor { Green, Blue, Purple, Red }

public static class SwordUpgrade
{
    public const int GemsPerUpgrade = 2;

    private static int[] gems = new int[4];           // câte diamante din fiecare culoare
    private static int[] checkpointGems = new int[4]; // copia de la ultimul checkpoint

    // Variabilele static se pot păstra între rulări în editor (ca la Pipe, Etapa 13),
    // așa că le resetăm la fiecare Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAll()
    {
        gems = new int[4];
        checkpointGems = new int[4];
    }

    // Nivelul sabiei: 1 + câte culori consecutive (în ordine) au minim 3 diamante
    public static int Level
    {
        get
        {
            int level = 1;
            for (int i = 0; i < gems.Length; i++)
            {
                if (gems[i] >= GemsPerUpgrade) level++;
                else break;
            }
            return level;
        }
    }

    public static int Damage => Level; // nivel 1 = damage 1 ... nivel 5 = damage 5

    public static int GetGems(GemColor color) => gems[(int)color]; // pentru meniul de stats

    public static void AddGem(GemColor color)
    {
        int levelBefore = Level;
        gems[(int)color]++;
        if (Level > levelBefore)
            Debug.Log("Sabia a urcat la nivelul " + Level + " (damage " + Damage + ")");
    }

    public static void SaveCheckpoint() { checkpointGems = (int[])gems.Clone(); }
    public static void RestoreCheckpoint() { gems = (int[])checkpointGems.Clone(); }
}
