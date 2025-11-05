using GameService.Base;

namespace GameService.Entities;

public class Category : BaseModel
{
    public string CategoryName { get; set; }
    public string CategoryDescription { get; set; }
}