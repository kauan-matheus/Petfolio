using Petfolio.Communication.Responses;

namespace Petfolio.Application.UseCase.Pet.GetById;

public class GetPetByIdUseCase
{
    public ResponsePetJson Execute(int id)
    {
        return new ResponsePetJson
        {
            Id = id,
            Name = "Pipoca",
            Type = Communication.Enums.PetType.Cat,
            Birthday = new DateTime(year: 2020, month: 1, day: 1)
        };
    }

}
