using Template.Domain.Entities;

namespace Template.Domain.Interfaces.Persistence.Repositories;

public interface IExemploRepository
{
	Task<IEnumerable<ExemploEntidade>> ObterPendentesAsync();

	Task AtualizarProcessadoAsync(long id);
}
