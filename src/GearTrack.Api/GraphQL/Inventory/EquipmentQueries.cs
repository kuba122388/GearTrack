using GearTrack.Application.Features.Inventory.Queries;
using HotChocolate;
using HotChocolate.Types;

//namespace GearTrack.Api.GraphQL.Inventory;

//[ExtendObjectType(typeof(Query))]
//public class EquipmentQueries
//{
//    [UseProjection] 
//    [UseFiltering]  
//    [UseSorting]    
//    public IQueryable<GetEquipmentList.Response> GetEquipments(
//        [Service] GetEquipmentList.QueryExecutor executor)
//    {
//        return executor.Execute();
//    }

//    [UseProjection] // Nawet przy jednym rekordzie warto użyć projekcji dla wydajności
//    public IQueryable<GetEquipmentById.Response> GetEquipmentById(
//        Guid id,
//        [Service] GetEquipmentById.QueryExecutor executor)
//    {
//        // Tworzymy Request na miejscu i przekazujemy go do executora
//        return executor.Execute(new GetEquipmentById.Request(id));
//    }
//}