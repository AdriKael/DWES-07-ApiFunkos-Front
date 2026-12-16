using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Services.Interfaces;

/// <summary>
///     Catálogo de funkos: las operaciones que necesita la tienda.
///     El servicio trabaja con la entidad y devuelve DTOs: la vista nunca toca el modelo de la base de datos.
/// </summary>
public interface IFunkoService
{
    /// <summary>Devuelve todo el catálogo ordenado por nombre.</summary>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Lista de funkos en formato DTO.</returns>
    Task<IReadOnlyList<FunkoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Busca un funko por su identificador.</summary>
    /// <param name="id">Identificador del funko.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El funko en formato DTO, o null si no existe.</returns>
    Task<FunkoDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Crea un funko nuevo.
    ///     El índice único de nombre en la base de datos garantiza que no se repita:
    ///     si ya existe, no lanza excepción, devuelve null y el formulario avisa al usuario.
    /// </summary>
    /// <param name="funko">Funko a crear (con Id a 0).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El funko creado en formato DTO, o null si el nombre ya existía.</returns>
    Task<FunkoDto?> CreateAsync(Funko funko, CancellationToken cancellationToken = default);

    /// <summary>Actualiza un funko existente.</summary>
    /// <param name="id">Identificador del funko a actualizar.</param>
    /// <param name="funko">Funko con los datos nuevos.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El funko actualizado en formato DTO, o null si no existe.</returns>
    Task<FunkoDto?> UpdateAsync(long id, Funko funko, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Da de baja un funko del catálogo.
    ///     Es una baja lógica: el funko se conserva pero queda marcado como inactivo.
    /// </summary>
    /// <param name="id">Identificador del funko a dar de baja.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>true si se dio de baja; false si no existía.</returns>
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Reactiva un funko dado de baja.</summary>
    Task<bool> RestoreAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Valida y descuenta el stock de todas las líneas de una compra.</summary>
    Task<bool> ComprarAsync(IReadOnlyCollection<LineaCarrito> lineas, CancellationToken cancellationToken = default);
}