using System;
using System.Collections.Generic;

public class TechTreeModel
{
    private Dictionary<int,TechModel>  _techModelsById;

    public TechTreeModel(Dictionary<int,TechModel>  techModelsById)
    {
        _techModelsById = techModelsById;
    }
}
