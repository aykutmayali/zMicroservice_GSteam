using GameService.Base;

namespace GameService.Entities;

public class Game : BaseModel
{
    public string GameName { get; set; }
    public string GameDescription { get; set; }
}