using System;
using System.Collections.Generic;

public class StatusChanger
{
    private Dictionary<int,RelationStatus> _relationStatuses;

    public StatusChanger()
    {
        _relationStatuses = new Dictionary<int, RelationStatus>();
        List<RelationStatus> statuses = PossibleRelationStatus.GetPossibleStatus();

        foreach (RelationStatus status in statuses)
        {
            if (_relationStatuses.TryAdd(status.GetStatusNumber(), status) == false)
                throw new ArgumentException(nameof(status));
        }
    }
    
    public RelationStatus ChangeStatus(RelationStatus currentStatus, int change)
    {
        int newStatusNumber = currentStatus.GetStatusNumber() +  change;

        if (_relationStatuses.ContainsKey(newStatusNumber))
        {
            return _relationStatuses[newStatusNumber];
        }
        else
        {
            if (newStatusNumber < 0)
                return _relationStatuses[0];
            
            if(_relationStatuses.ContainsKey(_relationStatuses.Keys.Count - 1))
                return _relationStatuses[_relationStatuses.Keys.Count - 1];
            
            throw new ArgumentException(nameof(newStatusNumber));
        }
    }
}
