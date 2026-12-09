using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIControl : MonoBehaviour
{
    [SerializeField] private Transform[] _carPlaces;
    
    // Монеты
    [SerializeField] private TextMeshProUGUI _moneyCount;
    private int _countMoney = 0;

    // Места разгрузки
    [SerializeField] private TextMeshProUGUI _carPlaceText;
    [SerializeField] private Button _upCountCarPlace;

    // Количества мусора в грузовике
    [SerializeField] private TextMeshProUGUI _countGarbageText;
    [SerializeField] private Button _upCountGarbage;

    // Скорость грузовика
    [SerializeField] private TextMeshProUGUI _garbageTruckSpeedText;
    [SerializeField] private Button _upGarbageTruckSpeed;

    // скорость разгрузки
    [SerializeField] private TextMeshProUGUI _garbageTruckSpeedUnloadText;
    [SerializeField] private Button _upGarbageTruckSpeedUnload;



    private void OnEnable()
    {   // стартовая настройки 
        ProjectSetting.Initialization(_carPlaces.Length, 1, 2, 1);

        _upCountCarPlace.onClick.AddListener(AddCarPlace);
        _upCountGarbage.onClick.AddListener(AddCountGarbaga);
        _upGarbageTruckSpeed.onClick.AddListener(AddSpeedGarbageTruck);
        _upGarbageTruckSpeedUnload.onClick.AddListener(AddSpeedUnLoadGarbageTruck);
        GarbagePlace.OnThrowAway += AddMoney;
    }

    private void OnDisable()
    {
        _upCountCarPlace.onClick.RemoveListener(AddCarPlace);
        _upCountGarbage.onClick.RemoveListener(AddCountGarbaga);
        _upGarbageTruckSpeed.onClick.RemoveListener(AddSpeedGarbageTruck);
        _upGarbageTruckSpeedUnload.onClick.RemoveListener(AddSpeedUnLoadGarbageTruck);
        GarbagePlace.OnThrowAway -= AddMoney;
    }

    private void Awake()
    {
        for(int i = ProjectSetting.IndexCarPlace; i < ProjectSetting.MaxIndexCarPlace; i++)
        {
            _carPlaces[i].gameObject.SetActive(false);
        }
        
        _carPlaceText.text = $"{ProjectSetting.IndexCarPlace}/{ProjectSetting.MaxIndexCarPlace}";
        _countGarbageText.text = $"{ProjectSetting.GarabaCount}/{ProjectSetting.MaxGarbagaCount}";
        _garbageTruckSpeedText.text = $"{ProjectSetting.CurrentTruckSpeed}/{ProjectSetting.MaxTruckSpeed}";
        _garbageTruckSpeedUnloadText.text = $"{ProjectSetting.CurrentSpeedUnload}/{ProjectSetting.MaxSpeedUnLoad}";
    }

    private void AddCarPlace()
    {
        if(ProjectSetting.IndexCarPlace < _carPlaces.Length)
        {
            _carPlaces[ProjectSetting.IndexCarPlace].gameObject.SetActive(true);
            ProjectSetting.AddCarPlace();
        }
        else
        {
            _upCountCarPlace.interactable = false;
        }

        _carPlaceText.text = $"{ProjectSetting.IndexCarPlace}/{ProjectSetting.MaxIndexCarPlace}";
    }

    private void AddCountGarbaga()
    {
        if(ProjectSetting.GarabaCount < ProjectSetting.MaxGarbagaCount)
        {
            ProjectSetting.UpGarbagaCount();
        }
        else
        {
            _upCountGarbage.interactable = false;
        }

        _countGarbageText.text = $"{ProjectSetting.GarabaCount}/{ProjectSetting.MaxGarbagaCount}";
    }

    private void AddSpeedGarbageTruck()
    {
        if(ProjectSetting.CurrentTruckSpeed < ProjectSetting.MaxTruckSpeed)
        {
            ProjectSetting.UpTruckSpeed();
        }
        else
        {
            _upGarbageTruckSpeed.interactable = false;
        }

        _garbageTruckSpeedText.text = $"{ProjectSetting.CurrentTruckSpeed}/{ProjectSetting.MaxTruckSpeed}";
    }

    private void AddSpeedUnLoadGarbageTruck()
    {
        if(ProjectSetting.CurrentSpeedUnload < ProjectSetting.MaxSpeedUnLoad)
        {
            ProjectSetting.UpGarbagaTimeUnLoadCount();
        }
        else
        {
            _upGarbageTruckSpeedUnload.interactable = false;
        }

        _garbageTruckSpeedUnloadText.text = $"{ProjectSetting.CurrentSpeedUnload}/{ProjectSetting.MaxSpeedUnLoad}";
    }

    private void AddMoney(Garbaga garbaga)
    {
        _countMoney += garbaga.Price;
        _moneyCount.text = _countMoney.ToString();
        Destroy(garbaga.gameObject);
    }

}
