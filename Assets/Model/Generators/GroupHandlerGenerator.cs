using System.Collections.Generic;

public  class GroupHandlerGenerator
{
 private List<GroupModel>  _groups;

 public GroupHandlerGenerator(List<GroupModel> groups)
 {
   _groups = groups;
 }
 
 public GroupHandler Generate()
 {
  return new GroupHandler(_groups);
 }
}
