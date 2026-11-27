using ApiFunkosFront.Dto.Funkos;

namespace ApiFunkosFront.GraphQL.Types;

public record FunkosPaginados(IReadOnlyList<FunkoDto> Items, int Total, int Pagina, int TamanoPagina);