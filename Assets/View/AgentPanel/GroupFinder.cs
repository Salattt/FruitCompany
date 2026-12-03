using System;
using System.Collections.Generic;
using UnityEngine;

public class GroupFinder : MonoBehaviour
{
  [SerializeField] private SphereCollider  _sphereCollider;

  private List<int> _groupPlaces;

  private int _lastGroupPlace;
  
  public event Action<int> GroupFiend;
  public event Action <int> GroupRemoved;

  private void Awake()
  {
    _groupPlaces = new List<int>();
  }

  public bool TryGetLastGroupPlace(out int groupPlace)
  {
    groupPlace = -1;
    
    if(_lastGroupPlace == -1)
      return false;
    
    groupPlace = _lastGroupPlace;
    
    return true;
  }
  
  private void OnTriggerEnter(Collider other)
  {
    if (other.TryGetComponent(out GroupPlace groupPlace))
    {
      if(_lastGroupPlace != -1)
        _groupPlaces.Add(_lastGroupPlace);

      if (_groupPlaces.Contains(groupPlace.Id))
        _groupPlaces.Remove(groupPlace.Id);
      
      _lastGroupPlace = groupPlace.Id;
      
      GroupFiend?.Invoke(_lastGroupPlace);
    }
  }

  private void OnTriggerExit(Collider other)
  {
    if (other.TryGetComponent(out GroupPlace groupPlace))
    {
      if (_groupPlaces.Contains(groupPlace.Id))
        _groupPlaces.Remove(groupPlace.Id);

      if (_lastGroupPlace == groupPlace.Id)
      {
        if (_groupPlaces.Count == 0)
        {
          _lastGroupPlace = -1;
        }
        else
        {
          _lastGroupPlace = _groupPlaces[^1];
          
          GroupFiend?.Invoke(_lastGroupPlace);
        }

        GroupRemoved?.Invoke(groupPlace.Id);
      }
    }
  }
}
