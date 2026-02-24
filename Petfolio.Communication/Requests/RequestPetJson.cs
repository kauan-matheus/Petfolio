using Petfolio.Communication.Enums;

namespace Petfolio.Communication.Requests;

public class RequestPetJson
{
    public string Name { get; set; } = String.Empty;
    public DateTime Birthday { get; set; }
    public PetType Type { get; set; }

}
