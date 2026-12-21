using System;
using System.Collections.Generic;
using UnityEngine;

public class IslandGroupCountToBananaMultiplicatorCalculator
{
    private Dictionary<int, int> _islandGroupCountById;

    public IslandGroupCountToBananaMultiplicatorCalculator()
    {
        _islandGroupCountById = new Dictionary<int, int>();
    }
    
    public void AddIsland(int groupId,int groupCount)
    {
        if (_islandGroupCountById.TryAdd(groupId, groupCount) == false)
        {
            throw new ArgumentOutOfRangeException(nameof(groupCount));
        }
    }

    public void IslandGroupCountDecrease(int islandId)
    {
        if (_islandGroupCountById.TryGetValue(islandId, out var groupCount))
        {
            _islandGroupCountById[islandId]--;
            
            if(groupCount <= 0)
                throw new ArgumentOutOfRangeException(groupCount.ToString(),nameof(groupCount));
        }
    }

    public float Calculate()
    {
        float multiplicator = 0;

        foreach (KeyValuePair<int, int> groupCount in _islandGroupCountById)
        {
            multiplicator += multiplicatorFromGroupCount(groupCount.Value);
        }
        
        return multiplicator;
    }

    private float multiplicatorFromGroupCount(int groupCount)
    {
        return 1f - (1f / (float)Math.Pow(2,(groupCount - 1)));
    }
}
