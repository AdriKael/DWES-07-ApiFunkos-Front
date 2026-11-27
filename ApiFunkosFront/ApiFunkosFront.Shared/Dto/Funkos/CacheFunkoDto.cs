namespace ApiFunkosFront.Dto.Funkos;

public record CacheFunkoDto(IReadOnlyList<FunkoDto> Funkos, int Total);