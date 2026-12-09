using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GarbagaTruck : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Garbaga _prefab;
    [SerializeField] private Transform _spawn;

    private Transform[] _targetPosition;
    private bool _isHaveTarget = false;
    private bool _isHaveGarbaga = true;
    private int _indexTarget = 0;
    private Coroutine _spawnGarbage = null;
    private BoxCollider2D _spawnGarbageZone = null;

    public bool IsHaveGarbage => _isHaveGarbaga;

    private void Update()
    {
        _speed = ProjectSetting.GarbagaTruckSpeed;

        if(_isHaveTarget == false)
        {
            StandartMove();
        }
        else
        {
            ToTargerMove();

            if(transform.position == _targetPosition[0].position && _isHaveGarbaga == true)
            {
                _indexTarget = 1;
                transform.Rotate(0,0,-90);
            }
            else if(transform.position == _targetPosition[1].position && _isHaveGarbaga == true)
            {
                if(_spawnGarbage == null)
                {       
                    _spawnGarbage = StartCoroutine(WaitCorutine());
                }
            }

            if(transform.position == _targetPosition[0].position && _isHaveGarbaga == false)
            {
                transform.Rotate(0,0,-90);
                _isHaveTarget = false;
            }

        }
    }

    public void SetCarPosition(Transform[] target)
    {
        if(_isHaveTarget == false)
        {
            _targetPosition = target;
            _isHaveTarget = true;
        }
    }

    private void StandartMove()
    {
        transform.position += transform.right * _speed * Time.deltaTime;
    }

    private void ToTargerMove()
    {
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition[_indexTarget].position, _speed * Time.deltaTime);
    }

    private IEnumerator WaitCorutine()
    {
        transform.Rotate(0,0,180);
        StartCoroutine(TrashOnLoad());
        
        yield return new WaitForSeconds(ProjectSetting.GarabaCount * ProjectSetting.GarbagaTimeOnload);
        _isHaveGarbaga = false;
        _indexTarget = 0;
        StopAllCoroutines();
    }

    private IEnumerator TrashOnLoad()
    {
        if(_spawnGarbageZone == null)
        {
            _spawnGarbageZone = FindAnyObjectByType<SpawnZone>().TakeZone();
        }


        for(int i= 0; i < ProjectSetting.GarabaCount; i++)
        {
            Garbaga garbaga = Instantiate(_prefab, _spawn.position, Quaternion.identity);
            garbaga.Jump(RandomPos());
            yield return new WaitForSeconds(ProjectSetting.GarbagaTimeOnload);
        }
    }

    private Vector2 RandomPos()
    {
        Bounds bounds = _spawnGarbageZone.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomY = Random.Range(bounds.min.y, bounds.max.y);

        return new Vector2(randomX, randomY);
    }
}
