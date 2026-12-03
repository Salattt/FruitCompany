using System;
using System.Collections.Generic;
using UnityEngine;

public class EmblemController : MonoBehaviour
{
    [SerializeField] private List<Emblem> _emblems;

    public void SetUpRelation(int emblemNumber, int newRelation)
    {
        if(emblemNumber < 0 || emblemNumber >= _emblems.Count)
            throw new ArgumentOutOfRangeException(nameof(emblemNumber));
        
        if(newRelation < 0)
            throw new ArgumentOutOfRangeException(nameof(newRelation));

        if (newRelation == 0)
        {
            _emblems[emblemNumber].ShowWarEmblem();
            return;
        }

        if (newRelation == 2)
        {
            _emblems[emblemNumber].ShowUnionEmblem();
            return;
        }
        
        _emblems[emblemNumber].ShowPeaceEmblem();
    }
}
