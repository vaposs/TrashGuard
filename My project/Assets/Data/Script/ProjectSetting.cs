using UnityEngine;
using UnityEngine.PlayerLoop;

public static class ProjectSetting
{
    // ГРУЗОВИК
    // Количество мусора
    private static int s_garbagaCount = 10;
    private static int s_maxGarbagaCount = 25;

    // Скорость грузовика
    private static float s_garbagaTruckSpeed = 2f;
    private static int s_currentGarbagaTruckSpeed = 1;
    private static int s_maxGarbagaTruckSpeed = 15;

    // Скорость разгрузки
    private static float s_garbagaTimeUnLoad = 2.1f;
    private static int s_currentGarbagaTruckSpeedUnLoad = 1;
    private static int s_maxGarbagaTruckSpeedUnLoad = 20;


    // деньги
    private static int s_priceGarbage = 1;

    // парковочные места

    private static int s_indexCarPlace = 8;
    private static int s_maxIndexCarPlace = 8;
    //-------------------------------------------------------------------------
    // Количество мусора
    public static int GarabaCount => s_garbagaCount;
    public static int MaxGarbagaCount => s_maxGarbagaCount;

    // Скорость разгрузки
    public static float GarbagaTimeOnload => s_garbagaTimeUnLoad;
    public static int CurrentSpeedUnload => s_currentGarbagaTruckSpeedUnLoad;
    public static int MaxSpeedUnLoad => s_maxGarbagaTruckSpeedUnLoad;
    
    // Скорость грузовика
    public static float GarbagaTruckSpeed => s_garbagaTruckSpeed;
    public static int CurrentTruckSpeed => s_currentGarbagaTruckSpeed;
    public static int MaxTruckSpeed => s_maxGarbagaTruckSpeed;

    // Количество парковочных мест
    public static int IndexCarPlace => s_indexCarPlace;
    public static int MaxIndexCarPlace => s_maxIndexCarPlace;

    // деньги
    public static int PriceGarbage => s_priceGarbage;

    public static void Initialization(int maxCountPlace, int currentSpeed, int countGarbage, int currentSpeedUnload)
    {
        s_maxIndexCarPlace = maxCountPlace;
        s_currentGarbagaTruckSpeed = currentSpeed;
        s_garbagaCount = countGarbage;
        s_currentGarbagaTruckSpeedUnLoad = currentSpeedUnload;
    }

    public static void AddCarPlace()
    {
        s_indexCarPlace++;
    }

    public static void UpGarbagaCount()
    {
        s_garbagaCount++;
    }

    public static void UpTruckSpeed()
    {
        s_currentGarbagaTruckSpeed++;
        s_garbagaTruckSpeed += 0.15f;
    }

    public static void UpGarbagaTimeUnLoadCount()
    {
        s_currentGarbagaTruckSpeedUnLoad++;
        s_garbagaTimeUnLoad -= 0.1f;
    }
}
