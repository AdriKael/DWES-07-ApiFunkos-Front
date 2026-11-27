using ApiFunkosFront.Dto.Categorias;

namespace ApiFunkosFront.GraphQL.Types;

public record CategoriasPaginadas(IReadOnlyList<CategoriaDto> Items, int Total, int Pagina, int TamanoPagina);