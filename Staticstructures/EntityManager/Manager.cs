using System.Security.Cryptography.X509Certificates;

public static class Manager
{
    //private list of students 
    private static  List<Entity> _entities = new List<Entity>(); 

    //get by id method 

   public static void ADD(Entity entity)
    {
        _entities.Add(entity);
    }
    public static Entity GetEntity(int id)
    {
        //find the entity with that id 
        for(int i=0; i < _entities.Count; i++)
        {
            if(_entities[i].Id == id)
            {
                return _entities[i];
            }
            
        }
        throw new Exception("entity not found");
    }
}
//get by id 
//add 
//
//  static classes independently ct like an object and method is called through them