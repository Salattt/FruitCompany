using System.Collections.Generic;

public static class PossibleRelationStatus
{
    public static List<RelationStatus> GetPossibleStatus()
    {
        return new List<RelationStatus> { new War(), new Peace(), new Union() };
    }

    public static RelationStatus GetDefault()
    {
        return new Peace();
    }
}
