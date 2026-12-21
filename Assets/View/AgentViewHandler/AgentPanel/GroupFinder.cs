using System;
using System.Collections.Generic;
using UnityEngine;

public class GroupFinder : MonoBehaviour
{
    private readonly List<GroupPlace> _groupPlaces = new();
    private GroupPlace _lastGroupPlace;

    public event Action<int, int> GroupFiend;
    public event Action<int, int> GroupRemoved;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out GroupPlace groupPlace))
            return;
        
        RemoveInactiveGroups();

        if (_lastGroupPlace == groupPlace)
            return;

        if (_lastGroupPlace != null)
            _groupPlaces.Add(_lastGroupPlace);

        _groupPlaces.Remove(groupPlace);
        _lastGroupPlace = groupPlace;

        GroupFiend?.Invoke(groupPlace.IslandId, groupPlace.Id);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out GroupPlace groupPlace))
            return;

        _groupPlaces.Remove(groupPlace);
        
        
        if (_lastGroupPlace == groupPlace)
        {
            _lastGroupPlace = GetLastActiveGroup();

            if (_lastGroupPlace != null)
                GroupFiend?.Invoke(_lastGroupPlace.IslandId, _lastGroupPlace.Id);
            else
                GroupFiend?.Invoke(-1, -1);
        }
        
        GroupRemoved?.Invoke(groupPlace.IslandId, groupPlace.Id);
    }

    private void RemoveInactiveGroups()
    {
        _groupPlaces.RemoveAll(group => group == null || !group.isActiveAndEnabled);

        if (_lastGroupPlace == null || !_lastGroupPlace.isActiveAndEnabled)
        {
            _lastGroupPlace = GetLastActiveGroup();

            if (_lastGroupPlace == null)
                GroupFiend?.Invoke(-1, -1);
            else
                GroupFiend?.Invoke(_lastGroupPlace.IslandId, _lastGroupPlace.Id);
        }
    }

    private GroupPlace GetLastActiveGroup()
    {
        while (_groupPlaces.Count > 0)
        {
            int lastIndex = _groupPlaces.Count - 1;
            GroupPlace group = _groupPlaces[lastIndex];

            _groupPlaces.RemoveAt(lastIndex);

            if (group != null && group.isActiveAndEnabled)
                return group;
        }

        return null;
    }
}